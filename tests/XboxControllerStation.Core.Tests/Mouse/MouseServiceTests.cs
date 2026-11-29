using XboxControllerStation.Core.Mouse;

namespace XboxControllerStation.Core.Tests.Mouse;

public class MouseServiceTests
{
    private const MouseInputFlags AbsoluteMove =
        MouseInputFlags.Move | MouseInputFlags.Absolute | MouseInputFlags.VirtualDesk;

    private readonly FakeMouseNative _native = new();
    private readonly MouseService _mouse;

    public MouseServiceTests()
    {
        _mouse = new MouseService(_native);
    }

    [Fact]
    public void MouseInputFlags_MatchWin32Values()
    {
        Assert.Equal(0x0001, (int)MouseInputFlags.Move);
        Assert.Equal(0x0002, (int)MouseInputFlags.LeftDown);
        Assert.Equal(0x0004, (int)MouseInputFlags.LeftUp);
        Assert.Equal(0x0008, (int)MouseInputFlags.RightDown);
        Assert.Equal(0x0010, (int)MouseInputFlags.RightUp);
        Assert.Equal(0x0800, (int)MouseInputFlags.Wheel);
        Assert.Equal(0x1000, (int)MouseInputFlags.HWheel);
        Assert.Equal(0x4000, (int)MouseInputFlags.VirtualDesk);
        Assert.Equal(0x8000, (int)MouseInputFlags.Absolute);
    }

    [Fact]
    public void Move_ZeroDelta_SendsNothing()
    {
        _mouse.Move(0, 0);

        Assert.Empty(_native.Sent);
    }

    [Theory]
    [InlineData(0, 0, 17, 30)]
    [InlineData(1919, 1079, 65518, 65505)]
    [InlineData(960, 540, 32785, 32798)]
    public void Move_SendsAbsoluteMoveToPixelCenter(int targetX, int targetY, int expectedX, int expectedY)
    {
        _native.CursorPosition = (100, 100);

        _mouse.Move(targetX - 100, targetY - 100);

        Assert.Equal([new MouseInput(AbsoluteMove, expectedX, expectedY, 0)], _native.Sent);
    }

    [Fact]
    public void Move_VirtualScreenWithNegativeOrigin_NormalizesRelativeToIt()
    {
        _native.VirtualScreen = (-1920, -1080, 3840, 2160);
        _native.CursorPosition = (10, 10);

        _mouse.Move(-1930, -10);

        Assert.Equal([new MouseInput(AbsoluteMove, 8, 32783, 0)], _native.Sent);
    }

    [Theory]
    [InlineData(-5000, 0, 17, 3064)]
    [InlineData(5000, 0, 65518, 3064)]
    [InlineData(0, -5000, 1723, 30)]
    [InlineData(0, 5000, 1723, 65505)]
    public void Move_BeyondVirtualScreen_ClampsToEdge(int dx, int dy, int expectedX, int expectedY)
    {
        _native.CursorPosition = (50, 50);

        _mouse.Move(dx, dy);

        Assert.Equal([new MouseInput(AbsoluteMove, expectedX, expectedY, 0)], _native.Sent);
    }

    [Theory]
    [InlineData(MouseButton.Left, MouseInputFlags.LeftDown, MouseInputFlags.LeftUp)]
    [InlineData(MouseButton.Right, MouseInputFlags.RightDown, MouseInputFlags.RightUp)]
    public void ButtonDownAndUp_SendMatchingFlagsAndTrackHeldState(
        MouseButton button, MouseInputFlags down, MouseInputFlags up)
    {
        _mouse.ButtonDown(button);
        Assert.Equal([button], _mouse.HeldButtons);

        _mouse.ButtonUp(button);
        Assert.Empty(_mouse.HeldButtons);

        Assert.Equal([new MouseInput(down, 0, 0, 0), new MouseInput(up, 0, 0, 0)], _native.Sent);
    }

    [Fact]
    public void ButtonDown_AlreadyHeld_SendsOnce()
    {
        _mouse.ButtonDown(MouseButton.Left);
        _mouse.ButtonDown(MouseButton.Left);

        Assert.Single(_native.Sent);
    }

    [Fact]
    public void ButtonUp_NotHeld_SendsNothing()
    {
        _mouse.ButtonUp(MouseButton.Right);

        Assert.Empty(_native.Sent);
    }

    [Fact]
    public void Scroll_VerticalOnly_SendsWheel()
    {
        _mouse.Scroll(120, 0);

        Assert.Equal([new MouseInput(MouseInputFlags.Wheel, 0, 0, 120)], _native.Sent);
    }

    [Fact]
    public void Scroll_HorizontalOnly_SendsHWheel()
    {
        _mouse.Scroll(0, -60);

        Assert.Equal([new MouseInput(MouseInputFlags.HWheel, 0, 0, -60)], _native.Sent);
    }

    [Fact]
    public void Scroll_Both_SendsWheelAndHWheel()
    {
        _mouse.Scroll(-30, 45);

        Assert.Equal(
            [new MouseInput(MouseInputFlags.Wheel, 0, 0, -30), new MouseInput(MouseInputFlags.HWheel, 0, 0, 45)],
            _native.Sent);
    }

    [Fact]
    public void Scroll_Zero_SendsNothing()
    {
        _mouse.Scroll(0, 0);

        Assert.Empty(_native.Sent);
    }

    [Fact]
    public void ReleaseAll_SendsUpForEveryHeldButtonAndClearsState()
    {
        _mouse.ButtonDown(MouseButton.Left);
        _mouse.ButtonDown(MouseButton.Right);
        _native.Sent.Clear();

        _mouse.ReleaseAll();

        Assert.Equal(
            [MouseInputFlags.LeftUp, MouseInputFlags.RightUp],
            _native.Sent.Select(i => i.Flags).Order());
        Assert.Empty(_mouse.HeldButtons);
    }

    [Fact]
    public void ReleaseAll_NothingHeld_SendsNothing()
    {
        _mouse.ReleaseAll();

        Assert.Empty(_native.Sent);
    }
}
