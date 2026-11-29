using System.Collections.ObjectModel;
using System.Windows.Input;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Mapping;

namespace XboxControllerStation.Core.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly InputMapper _mapper;
    private bool _isEmulationEnabled;
    private bool _isSettingsOpen;

    // Controller and mapper events arrive on the polling thread; dispatch moves them to the UI thread.
    public MainViewModel(
        IControllerSource controllers,
        InputMapper mapper,
        EmulationToggle toggle,
        SettingsViewModel settings,
        Action<Action> dispatch)
    {
        _mapper = mapper;
        Settings = settings;
        OpenSettingsCommand = new RelayCommand(() => IsSettingsOpen = true);
        CloseSettingsCommand = new RelayCommand(() => IsSettingsOpen = false);
        _isEmulationEnabled = mapper.IsEmulationEnabled;

        controllers.Connected += (_, slot) => dispatch(() => AddController(slot));
        controllers.Disconnected += (_, slot) => dispatch(() => RemoveController(slot));
        mapper.LastActiveSlotChanged += (_, slot) => dispatch(() => MarkActive(slot));
        toggle.Toggled += (_, enabled) => dispatch(() => IsEmulationEnabled = enabled);

        foreach (var slot in controllers.ConnectedSlots.Order())
        {
            Controllers.Add(CreateItem(slot));
        }
    }

    public ObservableCollection<ControllerItemViewModel> Controllers { get; } = [];

    public bool HasControllers => Controllers.Count > 0;

    public bool IsEmulationEnabled
    {
        get => _isEmulationEnabled;
        private set => SetProperty(ref _isEmulationEnabled, value);
    }

    public SettingsViewModel Settings { get; }

    public bool IsSettingsOpen
    {
        get => _isSettingsOpen;
        private set => SetProperty(ref _isSettingsOpen, value);
    }

    public ICommand OpenSettingsCommand { get; }

    public ICommand CloseSettingsCommand { get; }

    private ControllerItemViewModel CreateItem(int slot) =>
        new(slot, _mapper) { IsActive = _mapper.LastActiveSlot == slot };

    private void AddController(int slot)
    {
        if (Controllers.Any(c => c.Slot == slot))
        {
            return;
        }

        var index = Controllers.TakeWhile(c => c.Slot < slot).Count();
        Controllers.Insert(index, CreateItem(slot));
        OnPropertyChanged(nameof(HasControllers));
    }

    private void RemoveController(int slot)
    {
        var item = Controllers.FirstOrDefault(c => c.Slot == slot);
        if (item is null)
        {
            return;
        }

        Controllers.Remove(item);
        OnPropertyChanged(nameof(HasControllers));
    }

    private void MarkActive(int? slot)
    {
        foreach (var item in Controllers)
        {
            item.IsActive = item.Slot == slot;
        }
    }
}
