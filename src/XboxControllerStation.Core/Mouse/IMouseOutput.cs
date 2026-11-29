namespace XboxControllerStation.Core.Mouse;

public interface IMouseOutput
{
    IReadOnlyCollection<MouseButton> HeldButtons { get; }

    void Move(int dx, int dy);

    void ButtonDown(MouseButton button);

    void ButtonUp(MouseButton button);

    // Wheel units: 120 is one notch. Positive vertical scrolls up, positive horizontal scrolls right.
    void Scroll(int vertical, int horizontal);

    void ReleaseAll();
}
