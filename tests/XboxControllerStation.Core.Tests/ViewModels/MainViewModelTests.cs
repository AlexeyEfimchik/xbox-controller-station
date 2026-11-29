using Microsoft.Extensions.Time.Testing;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Mapping;
using XboxControllerStation.Core.Settings;
using XboxControllerStation.Core.Tests.Mapping;
using XboxControllerStation.Core.ViewModels;

namespace XboxControllerStation.Core.Tests.ViewModels;

public class MainViewModelTests
{
    private readonly FakeControllerSource _controllers = new();
    private readonly InputMapper _mapper;
    private readonly EmulationToggle _toggle;
    private readonly SettingsViewModel _settings = new(
        new SettingsService(new SettingsStore(Path.Combine(Path.GetTempPath(), "xcs-tests", Guid.NewGuid().ToString("N"), "settings.json"))),
        new LocalizationService(AppStrings.ResourceManager));
    private readonly Queue<Action> _pending = new();
    private bool _queueDispatch;

    public MainViewModelTests()
    {
        _mapper = new InputMapper(_controllers, new FakeMouseOutput(), () => AppSettings.Default, new FakeTimeProvider());
        _toggle = new EmulationToggle(_controllers, _mapper);
    }

    [Fact]
    public void Constructor_ListsAlreadyConnectedSlotsInOrder()
    {
        _controllers.Connect(3);
        _controllers.Connect(1);

        var vm = CreateViewModel();

        Assert.Equal([1, 3], vm.Controllers.Select(c => c.Slot));
        Assert.True(vm.HasControllers);
    }

    [Fact]
    public void Constructor_NoControllers_HasControllersIsFalse()
    {
        var vm = CreateViewModel();

        Assert.Empty(vm.Controllers);
        Assert.False(vm.HasControllers);
    }

    [Fact]
    public void Connect_InsertsRowInSlotOrder()
    {
        _controllers.Connect(4);
        var vm = CreateViewModel();

        _controllers.Connect(2);
        _controllers.Connect(3);

        Assert.Equal([2, 3, 4], vm.Controllers.Select(c => c.Slot));
    }

    [Fact]
    public void Connect_ExistingSlot_AddsNoDuplicate()
    {
        _controllers.Connect(1);
        var vm = CreateViewModel();

        _controllers.Connect(1);

        Assert.Single(vm.Controllers);
    }

    [Fact]
    public void ConnectAndDisconnect_UpdateHasControllersAndRaisePropertyChanged()
    {
        var vm = CreateViewModel();
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _controllers.Connect(1);
        Assert.True(vm.HasControllers);

        _controllers.Disconnect(1);
        Assert.Empty(vm.Controllers);
        Assert.False(vm.HasControllers);

        Assert.Equal([nameof(MainViewModel.HasControllers), nameof(MainViewModel.HasControllers)], changed);
    }

    [Fact]
    public void RowIsEnabled_ReflectsAndChangesMapperState()
    {
        _controllers.Connect(1);
        _mapper.SetEnabled(1, false);
        var vm = CreateViewModel();
        var row = vm.Controllers.Single();

        Assert.False(row.IsEnabled);

        row.IsEnabled = true;

        Assert.True(_mapper.IsEnabled(1));
        Assert.True(row.IsEnabled);
    }

    [Fact]
    public void RowIsEnabled_Set_RaisesPropertyChanged()
    {
        _controllers.Connect(1);
        var row = CreateViewModel().Controllers.Single();
        var changed = new List<string?>();
        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        row.IsEnabled = false;

        Assert.Equal([nameof(ControllerItemViewModel.IsEnabled)], changed);
    }

    [Fact]
    public void LastActiveSlot_MarksExactlyThatRow()
    {
        Connect(1);
        Connect(2);
        var vm = CreateViewModel();

        Press(2, ControllerButtons.Y);

        Assert.Equal([false, true], vm.Controllers.Select(c => c.IsActive));

        Press(1, ControllerButtons.A);

        Assert.Equal([true, false], vm.Controllers.Select(c => c.IsActive));
    }

    [Fact]
    public void LastActiveSlot_Cleared_UnmarksAllRows()
    {
        Connect(1);
        Connect(2);
        var vm = CreateViewModel();
        Press(1, ControllerButtons.Y);

        _controllers.Disconnect(1);

        Assert.All(vm.Controllers, c => Assert.False(c.IsActive));
    }

    [Fact]
    public void IsEmulationEnabled_FollowsToggleAndRaisesPropertyChanged()
    {
        Connect(1);
        var vm = CreateViewModel();
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        Assert.True(vm.IsEmulationEnabled);

        Press(1, ControllerButtons.Y | ControllerButtons.A);

        Assert.False(vm.IsEmulationEnabled);
        Assert.Contains(nameof(MainViewModel.IsEmulationEnabled), changed);
    }

    [Fact]
    public void Events_AreAppliedOnlyWhenDispatcherRuns()
    {
        var vm = CreateViewModel();
        _queueDispatch = true;

        _controllers.Connect(1);
        Assert.Empty(vm.Controllers);

        while (_pending.Count > 0)
        {
            _pending.Dequeue()();
        }

        Assert.Single(vm.Controllers);
    }

    [Fact]
    public void Settings_IsThePassedViewModel()
    {
        Assert.Same(_settings, CreateViewModel().Settings);
    }

    [Fact]
    public void SettingsCommands_OpenAndCloseSettings()
    {
        var vm = CreateViewModel();
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        Assert.False(vm.IsSettingsOpen);

        vm.OpenSettingsCommand.Execute(null);
        Assert.True(vm.IsSettingsOpen);

        vm.CloseSettingsCommand.Execute(null);
        Assert.False(vm.IsSettingsOpen);

        Assert.Equal([nameof(MainViewModel.IsSettingsOpen), nameof(MainViewModel.IsSettingsOpen)], changed);
    }

    private MainViewModel CreateViewModel() => new(_controllers, _mapper, _toggle, _settings, Dispatch);

    private void Dispatch(Action action)
    {
        if (_queueDispatch)
        {
            _pending.Enqueue(action);
        }
        else
        {
            action();
        }
    }

    private void Connect(int slot)
    {
        _controllers.Connect(slot);
        _controllers.Poll(slot, default);
    }

    private void Press(int slot, ControllerButtons buttons)
    {
        _controllers.Poll(slot, new ControllerState(buttons, default, default));
        _controllers.Poll(slot, default);
    }
}
