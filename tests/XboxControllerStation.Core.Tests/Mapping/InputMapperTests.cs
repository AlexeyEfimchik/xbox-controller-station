using Microsoft.Extensions.Time.Testing;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Mapping;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Tests.Mapping;

public class InputMapperTests
{
    private static readonly ControllerState Idle = default;

    private readonly FakeControllerSource _controllers = new();
    private readonly FakeMouseOutput _mouse = new();
    private readonly FakeTimeProvider _time = new();
    private AppSettings _settings = AppSettings.Default with { DeadZonePercent = 0 };
    private readonly InputMapper _mapper;

    public InputMapperTests()
    {
        _mapper = new InputMapper(_controllers, _mouse, () => _settings, _time);
    }

    [Fact]
    public void LeftStick_FullDeflection_MovesAtDefaultSpeed()
    {
        Connect(1);

        Tick(1, Left(1, 0));
        Tick(1, Left(1, 0));

        Assert.Equal([(10, 0), (10, 0)], _mouse.Moves);
    }

    [Fact]
    public void LeftStick_FirstPollAfterConnect_DoesNotMove()
    {
        _controllers.Connect(1);
        _time.Advance(TimeSpan.FromMilliseconds(10));

        _controllers.Poll(1, Left(1, 0));

        Assert.Empty(_mouse.Moves);
    }

    [Fact]
    public void LeftStick_Up_MovesCursorUp()
    {
        Connect(1);

        Tick(1, Left(0, 1));

        Assert.Equal([(0, -10)], _mouse.Moves);
    }

    [Fact]
    public void LeftStick_MaxSensitivity_DoublesSpeed()
    {
        _settings = _settings with { CursorSensitivity = 10 };
        Connect(1);

        Tick(1, Left(-1, 0));

        Assert.Equal([(-20, 0)], _mouse.Moves);
    }

    [Fact]
    public void LeftStick_HalfDeflection_UsesQuadraticCurveAndCarriesRemainder()
    {
        Connect(1);

        Tick(1, Left(0.5, 0));
        Tick(1, Left(0.5, 0));

        Assert.Equal([(2, 0), (3, 0)], _mouse.Moves);
    }

    [Fact]
    public void LeftStick_LongGapBetweenPolls_IsCappedAt50Ms()
    {
        Connect(1);

        Tick(1, Left(1, 0), TimeSpan.FromSeconds(1));

        Assert.Equal([(50, 0)], _mouse.Moves);
    }

    [Fact]
    public void LeftStick_InsideDeadZone_DoesNotMove()
    {
        _settings = _settings with { DeadZonePercent = 24 };
        Connect(1);

        Tick(1, Left(0.2, 0.1));

        Assert.Empty(_mouse.Moves);
    }

    [Fact]
    public void LeftStick_OutsideDeadZone_RescalesDeflection()
    {
        _settings = _settings with { DeadZonePercent = 24 };
        Connect(1);

        Tick(1, Left(0.62, 0));
        Tick(1, Left(0.62, 0));

        Assert.Equal([(2, 0), (3, 0)], _mouse.Moves);
    }

    [Fact]
    public void SettingsChange_AppliesOnNextPoll()
    {
        Connect(1);
        Tick(1, Left(1, 0));

        _settings = _settings with { CursorSensitivity = 10 };
        Tick(1, Left(1, 0));

        Assert.Equal([(10, 0), (20, 0)], _mouse.Moves);
    }

    [Theory]
    [InlineData(0, 1, 12, 0)]
    [InlineData(0, -1, -12, 0)]
    [InlineData(1, 0, 0, 12)]
    [InlineData(-1, 0, 0, -12)]
    public void RightStick_FullDeflection_ScrollsAtDefaultSpeed(double x, double y, int vertical, int horizontal)
    {
        Connect(1);

        Tick(1, Right(x, y));

        Assert.Equal([(vertical, horizontal)], _mouse.Scrolls);
    }

    [Fact]
    public void RightStick_FractionalUnits_AreCarriedOver()
    {
        Connect(1);

        Tick(1, Right(0, 0.5));
        Tick(1, Right(0, 0.5));

        Assert.Equal([(3, 0), (3, 0)], _mouse.Scrolls);
    }

    [Theory]
    [InlineData(ControllerButtons.X, "Left")]
    [InlineData(ControllerButtons.B, "Right")]
    public void Button_PressAndRelease_MirrorsMouseButton(ControllerButtons button, string mouseButton)
    {
        Connect(1);

        Tick(1, Buttons(button));
        Tick(1, Idle);

        Assert.Equal([$"{mouseButton} down", $"{mouseButton} up"], _mouse.ButtonEvents);
    }

    [Fact]
    public void Button_HeldAtConnect_IsBaselineAndDoesNotClick()
    {
        _controllers.Connect(1);
        Tick(1, Buttons(ControllerButtons.X));
        Tick(1, Buttons(ControllerButtons.X));

        Assert.Empty(_mouse.ButtonEvents);
    }

    [Fact]
    public void TwoControllers_MostRecentlyActivatedStickControlsCursor()
    {
        Connect(1);
        Connect(2);

        TickAll((1, Left(1, 0)), (2, Idle));
        TickAll((1, Left(1, 0)), (2, Left(0, 1)));
        TickAll((1, Left(1, 0)), (2, Left(0, 1)));

        Assert.Equal([(10, 0), (10, 0), (0, -10), (0, -10)], _mouse.Moves);
    }

    [Fact]
    public void TwoControllers_OwnerReleasesStick_OtherActiveStickTakesOver()
    {
        Connect(1);
        Connect(2);
        TickAll((1, Left(1, 0)), (2, Idle));
        TickAll((1, Left(1, 0)), (2, Left(0, 1)));

        TickAll((2, Idle), (1, Left(1, 0)));

        Assert.Equal([(10, 0), (10, 0), (0, -10), (10, 0)], _mouse.Moves);
    }

    [Fact]
    public void TwoControllers_ScrollOwnershipIsIndependentOfCursor()
    {
        Connect(1);
        Connect(2);

        TickAll((1, Left(1, 0)), (2, Right(0, 1)));
        TickAll((1, Left(1, 0)), (2, Right(0, 1)));

        Assert.Equal([(10, 0), (10, 0)], _mouse.Moves);
        Assert.Equal([(12, 0), (12, 0)], _mouse.Scrolls);
    }

    [Fact]
    public void TwoControllers_ReleaseFromOtherController_ReleasesButton()
    {
        Connect(1);
        Connect(2);

        Tick(1, Buttons(ControllerButtons.X));
        Tick(2, Buttons(ControllerButtons.X));
        Tick(2, Idle);
        Tick(1, Idle);

        Assert.Equal(["Left down", "Left up"], _mouse.ButtonEvents);
    }

    [Fact]
    public void Disconnect_WhileOwningHeldButton_ReleasesIt()
    {
        Connect(1);
        Tick(1, Buttons(ControllerButtons.X | ControllerButtons.B));

        _controllers.Disconnect(1);

        Assert.Empty(_mouse.HeldButtons);
    }

    [Fact]
    public void Disconnect_ButtonOwnedByOtherController_StaysHeld()
    {
        Connect(1);
        Connect(2);
        Tick(1, Buttons(ControllerButtons.X));
        Tick(2, Buttons(ControllerButtons.B));

        _controllers.Disconnect(1);

        Assert.Equal(["Left down", "Right down", "Left up"], _mouse.ButtonEvents);
    }

    [Fact]
    public void Disable_WhileOwningHeldButton_ReleasesIt()
    {
        Connect(1);
        Tick(1, Buttons(ControllerButtons.B));

        _mapper.SetEnabled(1, false);

        Assert.Equal(["Right down", "Right up"], _mouse.ButtonEvents);
        Assert.False(_mapper.IsEnabled(1));
    }

    [Fact]
    public void DisabledController_IsIgnored()
    {
        Connect(1);
        _mapper.SetEnabled(1, false);

        Tick(1, new ControllerState(ControllerButtons.X, new StickPosition(1, 0), new StickPosition(0, 1)));
        Tick(1, Idle);

        Assert.Empty(_mouse.Moves);
        Assert.Empty(_mouse.Scrolls);
        Assert.Empty(_mouse.ButtonEvents);
    }

    [Fact]
    public void Disable_StickOwner_OtherControllerTakesOver()
    {
        Connect(1);
        Connect(2);
        TickAll((1, Left(1, 0)), (2, Idle));
        TickAll((1, Left(1, 0)), (2, Left(0, 1)));

        _mapper.SetEnabled(2, false);
        TickAll((1, Left(1, 0)), (2, Left(0, 1)));

        Assert.Equal([(10, 0), (10, 0), (0, -10), (10, 0)], _mouse.Moves);
    }

    [Fact]
    public void ReEnable_StartsWithBaseline()
    {
        Connect(1);
        _mapper.SetEnabled(1, false);
        _mapper.SetEnabled(1, true);

        Tick(1, Buttons(ControllerButtons.X));
        Tick(1, Buttons(ControllerButtons.X));

        Assert.Empty(_mouse.ButtonEvents);
    }

    [Fact]
    public void IsEnabled_ByDefault_True()
    {
        Assert.True(_mapper.IsEnabled(3));
    }

    [Fact]
    public void LastActiveSlot_SetOnButtonEdgeAndStickActivation_RaisedOnlyOnChange()
    {
        var changes = new List<int?>();
        _mapper.LastActiveSlotChanged += (_, slot) => changes.Add(slot);
        Connect(1);
        Connect(2);

        Tick(1, Buttons(ControllerButtons.Y));
        Tick(1, Idle);
        Tick(2, Left(1, 0));
        Tick(2, Left(1, 0));
        Tick(1, Buttons(ControllerButtons.A));

        Assert.Equal([1, 2, 1], changes);
        Assert.Equal(1, _mapper.LastActiveSlot);
    }

    [Fact]
    public void LastActiveSlot_ClearedWhenThatControllerDisconnects()
    {
        var changes = new List<int?>();
        _mapper.LastActiveSlotChanged += (_, slot) => changes.Add(slot);
        Connect(1);
        Tick(1, Buttons(ControllerButtons.X));

        _controllers.Disconnect(1);

        Assert.Equal([1, null], changes);
        Assert.Null(_mapper.LastActiveSlot);
    }

    [Fact]
    public void Emulation_EnabledByDefault()
    {
        Assert.True(_mapper.IsEmulationEnabled);
    }

    [Fact]
    public void Emulation_TurnOff_ReleasesHeldButtons()
    {
        Connect(1);
        Tick(1, Buttons(ControllerButtons.X | ControllerButtons.B));

        _mapper.SetEmulationEnabled(false);

        Assert.False(_mapper.IsEmulationEnabled);
        Assert.Empty(_mouse.HeldButtons);
    }

    [Fact]
    public void Emulation_Off_IgnoresAllInput()
    {
        var lastActiveChanges = 0;
        _mapper.LastActiveSlotChanged += (_, _) => lastActiveChanges++;
        Connect(1);
        _mapper.SetEmulationEnabled(false);

        Tick(1, new ControllerState(ControllerButtons.X | ControllerButtons.Y, new StickPosition(1, 0), new StickPosition(0, 1)));
        Tick(1, Idle);

        Assert.Empty(_mouse.Moves);
        Assert.Empty(_mouse.Scrolls);
        Assert.Empty(_mouse.ButtonEvents);
        Assert.Equal(0, lastActiveChanges);
    }

    [Fact]
    public void Emulation_TurnOn_StartsWithBaselineAndResumes()
    {
        Connect(1);
        _mapper.SetEmulationEnabled(false);
        Tick(1, Buttons(ControllerButtons.X));

        _mapper.SetEmulationEnabled(true);
        Tick(1, new ControllerState(ControllerButtons.X, new StickPosition(1, 0), default));
        Tick(1, new ControllerState(ControllerButtons.X, new StickPosition(1, 0), default));

        Assert.Empty(_mouse.ButtonEvents);
        Assert.Equal([(10, 0)], _mouse.Moves);
    }

    private static ControllerState Left(double x, double y) => new(ControllerButtons.None, new StickPosition(x, y), default);

    private static ControllerState Right(double x, double y) => new(ControllerButtons.None, default, new StickPosition(x, y));

    private static ControllerState Buttons(ControllerButtons buttons) => new(buttons, default, default);

    private void Connect(int slot)
    {
        _controllers.Connect(slot);
        _controllers.Poll(slot, Idle);
    }

    private void TickAll(params (int Slot, ControllerState State)[] polls)
    {
        _time.Advance(TimeSpan.FromMilliseconds(10));
        foreach (var (slot, state) in polls)
        {
            _controllers.Poll(slot, state);
        }
    }

    private void Tick(int slot, ControllerState state, TimeSpan? step = null)
    {
        _time.Advance(step ?? TimeSpan.FromMilliseconds(10));
        _controllers.Poll(slot, state);
    }
}
