namespace XboxControllerStation.Core.Controllers;

public interface IControllerSource
{
    event EventHandler<int>? Connected;

    event EventHandler<int>? Disconnected;

    // Raised on every poll, not only on change, so held sticks keep producing movement.
    event EventHandler<ControllerStateEventArgs>? StatePolled;

    IReadOnlyList<int> ConnectedSlots { get; }

    void Vibrate(int slot);
}
