namespace XboxControllerStation.Core.Controllers;

public readonly record struct RawGamepad(ushort Buttons, short LeftThumbX, short LeftThumbY, short RightThumbX, short RightThumbY);

public interface IXInput
{
    bool TryGetState(int userIndex, out RawGamepad gamepad);

    void SetVibration(int userIndex, ushort leftMotor, ushort rightMotor);
}
