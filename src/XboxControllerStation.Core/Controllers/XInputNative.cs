using System.Runtime.InteropServices;

namespace XboxControllerStation.Core.Controllers;

public sealed partial class XInputNative : IXInput
{
    private const string Library = "xinput1_4.dll";
    private const uint ErrorSuccess = 0;

    public bool TryGetState(int userIndex, out RawGamepad gamepad)
    {
        if (XInputGetState((uint)userIndex, out var state) != ErrorSuccess)
        {
            gamepad = default;
            return false;
        }

        var g = state.Gamepad;
        gamepad = new RawGamepad(g.Buttons, g.ThumbLX, g.ThumbLY, g.ThumbRX, g.ThumbRY);
        return true;
    }

    public void SetVibration(int userIndex, ushort leftMotor, ushort rightMotor)
    {
        var vibration = new XInputVibration { LeftMotorSpeed = leftMotor, RightMotorSpeed = rightMotor };
        XInputSetState((uint)userIndex, in vibration);
    }

    [LibraryImport(Library)]
    private static partial uint XInputGetState(uint userIndex, out XInputState state);

    [LibraryImport(Library)]
    private static partial uint XInputSetState(uint userIndex, in XInputVibration vibration);

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputGamepad
    {
        public ushort Buttons;
        public byte LeftTrigger;
        public byte RightTrigger;
        public short ThumbLX;
        public short ThumbLY;
        public short ThumbRX;
        public short ThumbRY;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputState
    {
        public uint PacketNumber;
        public XInputGamepad Gamepad;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputVibration
    {
        public ushort LeftMotorSpeed;
        public ushort RightMotorSpeed;
    }
}
