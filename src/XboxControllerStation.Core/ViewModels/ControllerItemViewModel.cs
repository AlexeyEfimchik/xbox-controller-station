using XboxControllerStation.Core.Mapping;

namespace XboxControllerStation.Core.ViewModels;

public sealed class ControllerItemViewModel(int slot, InputMapper mapper) : ObservableObject
{
    private bool _isActive;

    public int Slot { get; } = slot;

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public bool IsEnabled
    {
        get => mapper.IsEnabled(Slot);
        set
        {
            if (value == mapper.IsEnabled(Slot))
            {
                return;
            }

            mapper.SetEnabled(Slot, value);
            OnPropertyChanged();
        }
    }
}
