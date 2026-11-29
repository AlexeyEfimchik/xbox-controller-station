using XboxControllerStation.Core.Mouse;

namespace XboxControllerStation.Core.Tests.Mapping;

internal sealed class FakeMouseOutput : IMouseOutput
{
    private readonly HashSet<MouseButton> _held = [];

    public List<(int Dx, int Dy)> Moves { get; } = [];

    public List<(int Vertical, int Horizontal)> Scrolls { get; } = [];

    public List<string> ButtonEvents { get; } = [];

    public IReadOnlyCollection<MouseButton> HeldButtons => _held.ToArray();

    public void Move(int dx, int dy) => Moves.Add((dx, dy));

    public void ButtonDown(MouseButton button)
    {
        if (_held.Add(button))
        {
            ButtonEvents.Add($"{button} down");
        }
    }

    public void ButtonUp(MouseButton button)
    {
        if (_held.Remove(button))
        {
            ButtonEvents.Add($"{button} up");
        }
    }

    public void Scroll(int vertical, int horizontal) => Scrolls.Add((vertical, horizontal));

    public void ReleaseAll()
    {
        foreach (var button in _held.ToArray())
        {
            ButtonUp(button);
        }
    }
}
