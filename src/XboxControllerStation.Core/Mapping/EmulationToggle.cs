using XboxControllerStation.Core.Controllers;

namespace XboxControllerStation.Core.Mapping;

public sealed class EmulationToggle
{
    private const ControllerButtons Combination = ControllerButtons.Y | ControllerButtons.A;

    private readonly IControllerSource _controllers;
    private readonly InputMapper _mapper;
    private readonly Dictionary<int, bool> _combinationHeld = [];

    public EmulationToggle(IControllerSource controllers, InputMapper mapper)
    {
        _controllers = controllers;
        _mapper = mapper;

        controllers.Connected += (_, slot) => _combinationHeld.Remove(slot);
        controllers.Disconnected += (_, slot) => _combinationHeld.Remove(slot);
        controllers.StatePolled += (_, e) => OnStatePolled(e.Slot, e.State.Buttons);
    }

    public event EventHandler<bool>? Toggled;

    private void OnStatePolled(int slot, ControllerButtons buttons)
    {
        var held = (buttons & Combination) == Combination;
        var hasBaseline = _combinationHeld.TryGetValue(slot, out var wasHeld);
        _combinationHeld[slot] = held;

        if (!hasBaseline || !held || wasHeld || !_mapper.IsEnabled(slot))
        {
            return;
        }

        var enabled = !_mapper.IsEmulationEnabled;
        _mapper.SetEmulationEnabled(enabled);
        _controllers.Vibrate(slot);
        Toggled?.Invoke(this, enabled);
    }
}
