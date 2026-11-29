using System.Runtime.InteropServices;

namespace XboxControllerStation.Core.Mouse;

public sealed partial class MouseNative : IMouseNative
{
    private const uint InputMouse = 0;
    private const int SmXVirtualScreen = 76;
    private const int SmYVirtualScreen = 77;
    private const int SmCxVirtualScreen = 78;
    private const int SmCyVirtualScreen = 79;

    public (int X, int Y) GetCursorPosition()
    {
        GetCursorPos(out var point);
        return (point.X, point.Y);
    }

    public (int Left, int Top, int Width, int Height) GetVirtualScreen() => (
        GetSystemMetrics(SmXVirtualScreen),
        GetSystemMetrics(SmYVirtualScreen),
        GetSystemMetrics(SmCxVirtualScreen),
        GetSystemMetrics(SmCyVirtualScreen));

    public void Send(ReadOnlySpan<MouseInput> inputs)
    {
        var native = new Input[inputs.Length];
        for (var i = 0; i < inputs.Length; i++)
        {
            native[i] = new Input
            {
                Type = InputMouse,
                Mouse = new MouseInputData
                {
                    Dx = inputs[i].X,
                    Dy = inputs[i].Y,
                    MouseData = unchecked((uint)inputs[i].Data),
                    Flags = (uint)inputs[i].Flags,
                },
            };
        }

        SendInput((uint)native.Length, native, Marshal.SizeOf<Input>());
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out Point point);

    [LibraryImport("user32.dll")]
    private static partial int GetSystemMetrics(int index);

    [LibraryImport("user32.dll")]
    private static partial uint SendInput(uint count, [In] Input[] inputs, int size);

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    // Only the mouse member of the Win32 INPUT union is declared; it is the largest member, so the size matches.
    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public MouseInputData Mouse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInputData
    {
        public int Dx;
        public int Dy;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public nint ExtraInfo;
    }
}
