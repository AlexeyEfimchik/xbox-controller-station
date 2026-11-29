namespace XboxControllerStation.Core.Mouse;

public sealed class MouseService(IMouseNative native) : IMouseOutput
{
    private const MouseInputFlags AbsoluteMove =
        MouseInputFlags.Move | MouseInputFlags.Absolute | MouseInputFlags.VirtualDesk;

    private readonly HashSet<MouseButton> _held = [];
    private readonly Lock _lock = new();

    public IReadOnlyCollection<MouseButton> HeldButtons
    {
        get
        {
            lock (_lock)
            {
                return _held.ToArray();
            }
        }
    }

    public void Move(int dx, int dy)
    {
        if (dx == 0 && dy == 0)
        {
            return;
        }

        var (x, y) = native.GetCursorPosition();
        var (left, top, width, height) = native.GetVirtualScreen();
        var targetX = Math.Clamp(x + dx, left, left + width - 1);
        var targetY = Math.Clamp(y + dy, top, top + height - 1);

        Send(new MouseInput(AbsoluteMove, Normalize(targetX - left, width), Normalize(targetY - top, height), 0));
    }

    public void ButtonDown(MouseButton button)
    {
        lock (_lock)
        {
            if (_held.Add(button))
            {
                Send(new MouseInput(DownFlag(button), 0, 0, 0));
            }
        }
    }

    public void ButtonUp(MouseButton button)
    {
        lock (_lock)
        {
            if (_held.Remove(button))
            {
                Send(new MouseInput(UpFlag(button), 0, 0, 0));
            }
        }
    }

    public void Scroll(int vertical, int horizontal)
    {
        if (vertical != 0)
        {
            Send(new MouseInput(MouseInputFlags.Wheel, 0, 0, vertical));
        }

        if (horizontal != 0)
        {
            Send(new MouseInput(MouseInputFlags.HWheel, 0, 0, horizontal));
        }
    }

    public void ReleaseAll()
    {
        lock (_lock)
        {
            foreach (var button in _held)
            {
                Send(new MouseInput(UpFlag(button), 0, 0, 0));
            }

            _held.Clear();
        }
    }

    // Targets the pixel center so the point maps back to the same pixel however Windows rounds (ADR-003).
    private static int Normalize(int offset, int size) => (int)((2L * offset + 1) * 65536 / (2L * size));

    private static MouseInputFlags DownFlag(MouseButton button) =>
        button == MouseButton.Left ? MouseInputFlags.LeftDown : MouseInputFlags.RightDown;

    private static MouseInputFlags UpFlag(MouseButton button) =>
        button == MouseButton.Left ? MouseInputFlags.LeftUp : MouseInputFlags.RightUp;

    private void Send(MouseInput input) => native.Send([input]);
}
