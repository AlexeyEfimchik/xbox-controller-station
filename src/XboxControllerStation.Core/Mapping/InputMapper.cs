using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Mouse;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Mapping;

public sealed class InputMapper
{
    private const double CursorPixelsPerSecondPerStep = 200;
    private const double ScrollNotchesPerSecondPerStep = 2;
    private const double WheelUnitsPerNotch = 120;
    private const ControllerButtons ActivityButtons =
        ControllerButtons.X | ControllerButtons.B | ControllerButtons.Y | ControllerButtons.A;

    private static readonly TimeSpan MaxTimeStep = TimeSpan.FromMilliseconds(50);

    private readonly IMouseOutput _mouse;
    private readonly Func<AppSettings> _settings;
    private readonly TimeProvider _time;
    private readonly object _sync = new();
    private readonly Dictionary<int, SlotState> _slots = [];
    private readonly HashSet<int> _disabled = [];
    private readonly Dictionary<MouseButton, int> _buttonOwners = [];
    private readonly StickChannel _cursor = new();
    private readonly StickChannel _scroll = new();
    private long _activationSequence;
    private bool _emulationEnabled = true;

    public InputMapper(IControllerSource controllers, IMouseOutput mouse, Func<AppSettings> settings, TimeProvider time)
    {
        _mouse = mouse;
        _settings = settings;
        _time = time;

        controllers.Connected += (_, slot) => Reset(slot);
        controllers.Disconnected += (_, slot) => Reset(slot);
        controllers.StatePolled += (_, e) => OnStatePolled(e.Slot, e.State);
    }

    public event EventHandler<int?>? LastActiveSlotChanged;

    public int? LastActiveSlot { get; private set; }

    public bool IsEmulationEnabled
    {
        get
        {
            lock (_sync)
            {
                return _emulationEnabled;
            }
        }
    }

    public void SetEmulationEnabled(bool enabled)
    {
        lock (_sync)
        {
            if (_emulationEnabled == enabled)
            {
                return;
            }

            _emulationEnabled = enabled;
            if (!enabled)
            {
                foreach (var button in _mouse.HeldButtons)
                {
                    _mouse.ButtonUp(button);
                }

                _slots.Clear();
            }
        }
    }

    public bool IsEnabled(int slot)
    {
        lock (_sync)
        {
            return !_disabled.Contains(slot);
        }
    }

    public void SetEnabled(int slot, bool enabled)
    {
        lock (_sync)
        {
            var changed = enabled ? _disabled.Remove(slot) : _disabled.Add(slot);
            if (changed)
            {
                Reset(slot);
            }
        }
    }

    private void Reset(int slot)
    {
        lock (_sync)
        {
            foreach (var button in _mouse.HeldButtons)
            {
                if (_buttonOwners.GetValueOrDefault(button) == slot)
                {
                    _mouse.ButtonUp(button);
                }
            }

            _slots.Remove(slot);

            if (LastActiveSlot == slot)
            {
                SetLastActive(null);
            }
        }
    }

    private void OnStatePolled(int slot, ControllerState state)
    {
        lock (_sync)
        {
            if (!_emulationEnabled || _disabled.Contains(slot))
            {
                return;
            }

            var settings = _settings();
            var deadZone = settings.DeadZonePercent / 100.0;
            var now = _time.GetTimestamp();

            if (!_slots.TryGetValue(slot, out var slotState))
            {
                _slots[slot] = new SlotState
                {
                    Buttons = state.Buttons,
                    LastTimestamp = now,
                    LeftActivation = IsActive(state.LeftStick, deadZone) ? ++_activationSequence : 0,
                    RightActivation = IsActive(state.RightStick, deadZone) ? ++_activationSequence : 0,
                };
                return;
            }

            var elapsed = _time.GetElapsedTime(slotState.LastTimestamp, now);
            var stepTicks = Math.Min(elapsed.Ticks, MaxTimeStep.Ticks);
            slotState.LastTimestamp = now;

            ProcessButtons(slot, slotState, state.Buttons);

            var left = Deflect(state.LeftStick, deadZone);
            var right = Deflect(state.RightStick, deadZone);
            slotState.LeftActivation = UpdateActivation(slot, slotState.LeftActivation, left.Active);
            slotState.RightActivation = UpdateActivation(slot, slotState.RightActivation, right.Active);

            var cursorSpeed = CursorPixelsPerSecondPerStep * settings.CursorSensitivity * left.Deflection * left.Deflection;
            var (dx, dy) = _cursor.Advance(
                slot,
                OwnerOf(s => s.LeftActivation),
                left.DirectionX * cursorSpeed,
                -left.DirectionY * cursorSpeed,
                stepTicks);
            if (dx != 0 || dy != 0)
            {
                _mouse.Move(dx, dy);
            }

            var scrollSpeed = ScrollNotchesPerSecondPerStep * settings.ScrollSpeed * WheelUnitsPerNotch * right.Deflection * right.Deflection;
            var (horizontal, vertical) = _scroll.Advance(
                slot,
                OwnerOf(s => s.RightActivation),
                right.DirectionX * scrollSpeed,
                right.DirectionY * scrollSpeed,
                stepTicks);
            if (vertical != 0 || horizontal != 0)
            {
                _mouse.Scroll(vertical, horizontal);
            }
        }
    }

    private void ProcessButtons(int slot, SlotState slotState, ControllerButtons buttons)
    {
        var pressed = buttons & ~slotState.Buttons;
        var released = slotState.Buttons & ~buttons;
        slotState.Buttons = buttons;

        ApplyEdge(slot, ControllerButtons.X, MouseButton.Left, pressed, released);
        ApplyEdge(slot, ControllerButtons.B, MouseButton.Right, pressed, released);

        if (((pressed | released) & ActivityButtons) != 0)
        {
            SetLastActive(slot);
        }
    }

    private void ApplyEdge(int slot, ControllerButtons controllerButton, MouseButton mouseButton, ControllerButtons pressed, ControllerButtons released)
    {
        if ((pressed & controllerButton) != 0)
        {
            _buttonOwners[mouseButton] = slot;
            _mouse.ButtonDown(mouseButton);
        }
        else if ((released & controllerButton) != 0)
        {
            _mouse.ButtonUp(mouseButton);
        }
    }

    private long UpdateActivation(int slot, long activation, bool active)
    {
        if (!active)
        {
            return 0;
        }

        if (activation != 0)
        {
            return activation;
        }

        SetLastActive(slot);
        return ++_activationSequence;
    }

    private int? OwnerOf(Func<SlotState, long> activation)
    {
        int? owner = null;
        long latest = 0;
        foreach (var (slot, state) in _slots)
        {
            var value = activation(state);
            if (value > latest)
            {
                latest = value;
                owner = slot;
            }
        }

        return owner;
    }

    private void SetLastActive(int? slot)
    {
        if (LastActiveSlot == slot)
        {
            return;
        }

        LastActiveSlot = slot;
        LastActiveSlotChanged?.Invoke(this, slot);
    }

    private static bool IsActive(StickPosition stick, double deadZone) => Deflect(stick, deadZone).Active;

    private static StickReading Deflect(StickPosition stick, double deadZone)
    {
        var magnitude = Math.Sqrt(stick.X * stick.X + stick.Y * stick.Y);
        if (magnitude <= deadZone || magnitude == 0)
        {
            return default;
        }

        var deflection = (Math.Min(magnitude, 1) - deadZone) / (1 - deadZone);
        return new StickReading(true, stick.X / magnitude, stick.Y / magnitude, deflection);
    }

    private readonly record struct StickReading(bool Active, double DirectionX, double DirectionY, double Deflection);

    private sealed class SlotState
    {
        public ControllerButtons Buttons { get; set; }

        public long LastTimestamp { get; set; }

        public long LeftActivation { get; set; }

        public long RightActivation { get; set; }
    }

    private sealed class StickChannel
    {
        private int? _owner;
        private double _remainderX;
        private double _remainderY;

        public (int X, int Y) Advance(int slot, int? owner, double velocityX, double velocityY, long stepTicks)
        {
            if (owner != _owner)
            {
                _owner = owner;
                _remainderX = 0;
                _remainderY = 0;
            }

            if (owner != slot)
            {
                return (0, 0);
            }

            return (Emit(ref _remainderX, velocityX, stepTicks), Emit(ref _remainderY, velocityY, stepTicks));
        }

        private static int Emit(ref double remainder, double velocity, long stepTicks)
        {
            var total = remainder + velocity * stepTicks / TimeSpan.TicksPerSecond;
            // Rounding to 6 decimals first removes floating-point noise such as 2.9999999 so whole units are not lost.
            var whole = (int)Math.Truncate(Math.Round(total, 6));
            remainder = total - whole;
            return whole;
        }
    }
}
