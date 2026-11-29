namespace XboxControllerStation.Core.Controllers;

public sealed class ControllerService(IXInput xinput, TimeProvider time) : IControllerSource
{
    public const int MaxControllers = 4;

    private const ushort ButtonA = 0x1000;
    private const ushort ButtonB = 0x2000;
    private const ushort ButtonX = 0x4000;
    private const ushort ButtonY = 0x8000;

    private const ushort VibrationStrength = 32767;

    private static readonly TimeSpan VibrationDuration = TimeSpan.FromMilliseconds(200);

    private readonly bool[] _connected = new bool[MaxControllers];
    private readonly ITimer?[] _vibrationTimers = new ITimer?[MaxControllers];
    private readonly Lock _vibrationLock = new();
    private volatile IReadOnlyList<int> _connectedSlots = [];

    public event EventHandler<int>? Connected;

    public event EventHandler<int>? Disconnected;

    public event EventHandler<ControllerStateEventArgs>? StatePolled;

    public IReadOnlyList<int> ConnectedSlots => _connectedSlots;

    public void Poll()
    {
        var connected = new List<int>();
        var disconnected = new List<int>();
        var states = new List<ControllerStateEventArgs>();

        for (var index = 0; index < MaxControllers; index++)
        {
            var slot = index + 1;

            if (!xinput.TryGetState(index, out var gamepad))
            {
                if (_connected[index])
                {
                    _connected[index] = false;
                    disconnected.Add(slot);
                }

                continue;
            }

            if (!_connected[index])
            {
                _connected[index] = true;
                connected.Add(slot);
            }

            states.Add(new ControllerStateEventArgs(slot, ToState(gamepad)));
        }

        if (connected.Count > 0 || disconnected.Count > 0)
        {
            _connectedSlots = Enumerable.Range(0, MaxControllers).Where(i => _connected[i]).Select(i => i + 1).ToArray();
        }

        connected.ForEach(slot => Connected?.Invoke(this, slot));
        disconnected.ForEach(slot => Disconnected?.Invoke(this, slot));
        states.ForEach(args => StatePolled?.Invoke(this, args));
    }

    public void Vibrate(int slot)
    {
        if (!_connectedSlots.Contains(slot))
        {
            return;
        }

        var index = slot - 1;
        lock (_vibrationLock)
        {
            xinput.SetVibration(index, VibrationStrength, VibrationStrength);
            _vibrationTimers[index] ??= time.CreateTimer(
                _ => xinput.SetVibration(index, 0, 0), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            _vibrationTimers[index]!.Change(VibrationDuration, Timeout.InfiniteTimeSpan);
        }
    }

    private static ControllerState ToState(RawGamepad gamepad) => new(
        ToButtons(gamepad.Buttons),
        new StickPosition(ToAxis(gamepad.LeftThumbX), ToAxis(gamepad.LeftThumbY)),
        new StickPosition(ToAxis(gamepad.RightThumbX), ToAxis(gamepad.RightThumbY)));

    private static ControllerButtons ToButtons(ushort raw)
    {
        var buttons = ControllerButtons.None;
        if ((raw & ButtonA) != 0) buttons |= ControllerButtons.A;
        if ((raw & ButtonB) != 0) buttons |= ControllerButtons.B;
        if ((raw & ButtonX) != 0) buttons |= ControllerButtons.X;
        if ((raw & ButtonY) != 0) buttons |= ControllerButtons.Y;
        return buttons;
    }

    private static double ToAxis(short value) => Math.Clamp(value / 32767.0, -1, 1);
}
