using Microsoft.Extensions.Time.Testing;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Mapping;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Tests.Mapping;

public class EmulationToggleTests
{
    private const ControllerButtons YA = ControllerButtons.Y | ControllerButtons.A;

    private readonly FakeControllerSource _controllers = new();
    private readonly InputMapper _mapper;
    private readonly EmulationToggle _toggle;
    private readonly List<bool> _toggled = [];

    public EmulationToggleTests()
    {
        _mapper = new InputMapper(_controllers, new FakeMouseOutput(), () => AppSettings.Default, new FakeTimeProvider());
        _toggle = new EmulationToggle(_controllers, _mapper);
        _toggle.Toggled += (_, enabled) => _toggled.Add(enabled);
    }

    [Fact]
    public void YA_Pressed_TurnsEmulationOffVibratesAndRaisesToggled()
    {
        Connect(1);

        Poll(1, YA);

        Assert.False(_mapper.IsEmulationEnabled);
        Assert.Equal([1], _controllers.VibratedSlots);
        Assert.Equal([false], _toggled);
    }

    [Fact]
    public void YA_PressedAgainAfterRelease_TurnsEmulationBackOn()
    {
        Connect(1);

        Poll(1, YA);
        Poll(1, ControllerButtons.None);
        Poll(1, YA);

        Assert.True(_mapper.IsEmulationEnabled);
        Assert.Equal([false, true], _toggled);
    }

    [Fact]
    public void YA_Held_TogglesOnce()
    {
        Connect(1);

        Poll(1, YA);
        Poll(1, YA);
        Poll(1, YA);

        Assert.Equal([false], _toggled);
    }

    [Theory]
    [InlineData(ControllerButtons.Y)]
    [InlineData(ControllerButtons.A)]
    public void YA_SecondButtonAddedWhileFirstHeld_Toggles(ControllerButtons first)
    {
        Connect(1);

        Poll(1, first);
        Poll(1, YA);

        Assert.Equal([false], _toggled);
    }

    [Fact]
    public void YA_ReleaseOneAndPressAgain_TogglesAgain()
    {
        Connect(1);

        Poll(1, YA);
        Poll(1, ControllerButtons.Y);
        Poll(1, YA);

        Assert.Equal([false, true], _toggled);
    }

    [Theory]
    [InlineData(ControllerButtons.Y)]
    [InlineData(ControllerButtons.A)]
    [InlineData(ControllerButtons.X | ControllerButtons.B)]
    public void OtherButtons_DoNotToggle(ControllerButtons buttons)
    {
        Connect(1);

        Poll(1, buttons);

        Assert.Empty(_toggled);
        Assert.True(_mapper.IsEmulationEnabled);
    }

    [Fact]
    public void YA_OnDisabledController_IsIgnored()
    {
        Connect(1);
        _mapper.SetEnabled(1, false);

        Poll(1, YA);

        Assert.Empty(_toggled);
        Assert.Empty(_controllers.VibratedSlots);
        Assert.True(_mapper.IsEmulationEnabled);
    }

    [Fact]
    public void YA_HeldAtConnect_DoesNotToggle()
    {
        _controllers.Connect(1);

        Poll(1, YA);
        Poll(1, YA);

        Assert.Empty(_toggled);
    }

    [Fact]
    public void YA_AfterReconnect_StartsFromBaseline()
    {
        Connect(1);
        Poll(1, ControllerButtons.Y);
        _controllers.Disconnect(1);
        _controllers.Connect(1);

        Poll(1, YA);
        Poll(1, YA);

        Assert.Empty(_toggled);
    }

    [Fact]
    public void YA_OnAnyController_TogglesGlobally()
    {
        Connect(1);
        Connect(2);

        Poll(2, YA);

        Assert.False(_mapper.IsEmulationEnabled);
        Assert.Equal([2], _controllers.VibratedSlots);
    }

    private void Connect(int slot)
    {
        _controllers.Connect(slot);
        Poll(slot, ControllerButtons.None);
    }

    private void Poll(int slot, ControllerButtons buttons) =>
        _controllers.Poll(slot, new ControllerState(buttons, default, default));
}
