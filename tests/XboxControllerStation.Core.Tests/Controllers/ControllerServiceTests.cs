using Microsoft.Extensions.Time.Testing;
using XboxControllerStation.Core.Controllers;

namespace XboxControllerStation.Core.Tests.Controllers;

public class ControllerServiceTests
{
    private readonly FakeXInput _xinput = new();
    private readonly FakeTimeProvider _time = new();
    private readonly ControllerService _service;

    public ControllerServiceTests()
    {
        _service = new ControllerService(_xinput, _time);
    }

    [Fact]
    public void Poll_NoControllers_RaisesNothing()
    {
        var raised = false;
        _service.Connected += (_, _) => raised = true;
        _service.StatePolled += (_, _) => raised = true;

        _service.Poll();

        Assert.False(raised);
        Assert.Empty(_service.ConnectedSlots);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(3, 4)]
    public void Poll_ControllerAppears_RaisesConnectedWithSlot(int userIndex, int expectedSlot)
    {
        var connected = new List<int>();
        _service.Connected += (_, slot) => connected.Add(slot);
        _xinput.Connect(userIndex);

        _service.Poll();

        Assert.Equal([expectedSlot], connected);
        Assert.Equal([expectedSlot], _service.ConnectedSlots);
    }

    [Fact]
    public void Poll_ControllerStaysConnected_RaisesConnectedOnce()
    {
        var count = 0;
        _service.Connected += (_, _) => count++;
        _xinput.Connect(0);

        _service.Poll();
        _service.Poll();

        Assert.Equal(1, count);
    }

    [Fact]
    public void Poll_ControllerDisappears_RaisesDisconnectedAndRemovesIt()
    {
        var disconnected = new List<int>();
        _service.Disconnected += (_, slot) => disconnected.Add(slot);
        _xinput.Connect(1);
        _service.Poll();

        _xinput.Disconnect(1);
        _service.Poll();

        Assert.Equal([2], disconnected);
        Assert.Empty(_service.ConnectedSlots);
    }

    [Fact]
    public void Poll_FourControllers_ListsThemOrderedBySlot()
    {
        foreach (var index in new[] { 2, 0, 3, 1 })
        {
            _xinput.Connect(index);
        }

        _service.Poll();

        Assert.Equal([1, 2, 3, 4], _service.ConnectedSlots);
    }

    [Fact]
    public void Poll_RaisesStatePolledOnEveryPollForEachConnectedController()
    {
        var polled = new List<int>();
        _service.StatePolled += (_, e) => polled.Add(e.Slot);
        _xinput.Connect(0);
        _xinput.Connect(2);

        _service.Poll();
        _service.Poll();

        Assert.Equal([1, 3, 1, 3], polled);
    }

    [Theory]
    [InlineData((ushort)0x1000, ControllerButtons.A)]
    [InlineData((ushort)0x2000, ControllerButtons.B)]
    [InlineData((ushort)0x4000, ControllerButtons.X)]
    [InlineData((ushort)0x8000, ControllerButtons.Y)]
    [InlineData((ushort)0xF000, ControllerButtons.A | ControllerButtons.B | ControllerButtons.X | ControllerButtons.Y)]
    [InlineData((ushort)0x0FFF, ControllerButtons.None)]
    public void Poll_MapsFaceButtonsAndIgnoresOthers(ushort raw, ControllerButtons expected)
    {
        _xinput.Connect(0, new RawGamepad(raw, 0, 0, 0, 0));

        Assert.Equal(expected, PollSingleState().Buttons);
    }

    [Fact]
    public void Poll_NormalizesStickAxes()
    {
        _xinput.Connect(0, new RawGamepad(0, 32767, -32768, 0, 16384));

        var state = PollSingleState();

        Assert.Equal(new StickPosition(1, -1), state.LeftStick);
        Assert.Equal(0, state.RightStick.X);
        Assert.Equal(16384 / 32767.0, state.RightStick.Y, precision: 10);
    }

    [Fact]
    public void Vibrate_ConnectedSlot_RunsHalfStrengthFor200Ms()
    {
        _xinput.Connect(1);
        _service.Poll();

        _service.Vibrate(2);
        Assert.Equal([(1, (ushort)32767, (ushort)32767)], _xinput.VibrationCalls);

        _time.Advance(TimeSpan.FromMilliseconds(199));
        Assert.Single(_xinput.VibrationCalls);

        _time.Advance(TimeSpan.FromMilliseconds(1));
        Assert.Equal((1, (ushort)0, (ushort)0), _xinput.VibrationCalls[^1]);
    }

    [Fact]
    public void Vibrate_RepeatedCall_RestartsPeriod()
    {
        _xinput.Connect(0);
        _service.Poll();

        _service.Vibrate(1);
        _time.Advance(TimeSpan.FromMilliseconds(150));
        _service.Vibrate(1);
        _time.Advance(TimeSpan.FromMilliseconds(150));

        Assert.DoesNotContain((0, (ushort)0, (ushort)0), _xinput.VibrationCalls);

        _time.Advance(TimeSpan.FromMilliseconds(50));
        Assert.Equal((0, (ushort)0, (ushort)0), _xinput.VibrationCalls[^1]);
    }

    [Fact]
    public void Vibrate_DisconnectedSlot_IsIgnored()
    {
        _service.Vibrate(1);

        Assert.Empty(_xinput.VibrationCalls);
    }

    private ControllerState PollSingleState()
    {
        ControllerState? state = null;
        _service.StatePolled += (_, e) => state = e.State;
        _service.Poll();
        return state!.Value;
    }
}
