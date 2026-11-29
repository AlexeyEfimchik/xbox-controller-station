using XboxControllerStation.Core.Mouse;

namespace XboxControllerStation.Core.Tests.Mouse;

internal sealed class FakeMouseNative : IMouseNative
{
    public (int X, int Y) CursorPosition { get; set; }

    public (int Left, int Top, int Width, int Height) VirtualScreen { get; set; } = (0, 0, 1920, 1080);

    public List<MouseInput> Sent { get; } = [];

    public (int X, int Y) GetCursorPosition() => CursorPosition;

    public (int Left, int Top, int Width, int Height) GetVirtualScreen() => VirtualScreen;

    public void Send(ReadOnlySpan<MouseInput> inputs) => Sent.AddRange(inputs.ToArray());
}
