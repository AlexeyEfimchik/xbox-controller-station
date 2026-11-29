using XboxControllerStation.Core.Controllers;

namespace XboxControllerStation.Core.Tests.Mapping;

internal sealed class FakeControllerSource : IControllerSource
{
    private readonly SortedSet<int> _connected = [];

    public event EventHandler<int>? Connected;

    public event EventHandler<int>? Disconnected;

    public event EventHandler<ControllerStateEventArgs>? StatePolled;

    public IReadOnlyList<int> ConnectedSlots => _connected.ToArray();

    public void Connect(int slot)
    {
        _connected.Add(slot);
        Connected?.Invoke(this, slot);
    }

    public void Disconnect(int slot)
    {
        _connected.Remove(slot);
        Disconnected?.Invoke(this, slot);
    }

    public void Poll(int slot, ControllerState state) =>
        StatePolled?.Invoke(this, new ControllerStateEventArgs(slot, state));

    public List<int> VibratedSlots { get; } = [];

    public void Vibrate(int slot) => VibratedSlots.Add(slot);
}
