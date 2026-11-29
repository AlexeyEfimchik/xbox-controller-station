namespace XboxControllerStation.Core.Controllers;

public readonly record struct ControllerState(ControllerButtons Buttons, StickPosition LeftStick, StickPosition RightStick);

public sealed class ControllerStateEventArgs(int slot, ControllerState state) : EventArgs
{
    public int Slot { get; } = slot;

    public ControllerState State { get; } = state;
}
