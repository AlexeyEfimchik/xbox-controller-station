namespace XboxControllerStation.Core.Mouse;

public interface IMouseNative
{
    (int X, int Y) GetCursorPosition();

    (int Left, int Top, int Width, int Height) GetVirtualScreen();

    void Send(ReadOnlySpan<MouseInput> inputs);
}
