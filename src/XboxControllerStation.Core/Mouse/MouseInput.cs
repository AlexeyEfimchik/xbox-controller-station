namespace XboxControllerStation.Core.Mouse;

// Values equal the Win32 MOUSEEVENTF_* constants so the native wrapper passes them through unchanged.
[Flags]
public enum MouseInputFlags
{
    None = 0,
    Move = 0x0001,
    LeftDown = 0x0002,
    LeftUp = 0x0004,
    RightDown = 0x0008,
    RightUp = 0x0010,
    Wheel = 0x0800,
    HWheel = 0x1000,
    VirtualDesk = 0x4000,
    Absolute = 0x8000,
}

public readonly record struct MouseInput(MouseInputFlags Flags, int X, int Y, int Data);
