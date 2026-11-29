using XboxControllerStation.Core.Controllers;

namespace XboxControllerStation.Core.Tests.Controllers;

internal sealed class FakeXInput : IXInput
{
    private readonly RawGamepad?[] _gamepads = new RawGamepad?[4];

    public List<(int UserIndex, ushort Left, ushort Right)> VibrationCalls { get; } = [];

    public void Connect(int userIndex, RawGamepad gamepad = default) => _gamepads[userIndex] = gamepad;

    public void Disconnect(int userIndex) => _gamepads[userIndex] = null;

    public bool TryGetState(int userIndex, out RawGamepad gamepad)
    {
        gamepad = _gamepads[userIndex] ?? default;
        return _gamepads[userIndex].HasValue;
    }

    public void SetVibration(int userIndex, ushort leftMotor, ushort rightMotor) =>
        VibrationCalls.Add((userIndex, leftMotor, rightMotor));
}
