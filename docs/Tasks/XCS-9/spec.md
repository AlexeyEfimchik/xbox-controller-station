# XCS-9: Spec — Main window

Task: [task.md](task.md)

## Layout

```
+------------------------------------------+
| Xbox Controller Station          _ [] X  |
+------------------------------------------+
|  Emulation:  (●) On                      |
|------------------------------------------|
|  ● Controller 1                 [ On  ]  |
|  ○ Controller 2                 [ Off ]  |
|                                          |
|                          [ Settings ]    |
+------------------------------------------+
```

- One row per connected controller, ordered by slot.
- ● (filled, highlighted row) = last active controller; ○ = others.
- Switch per row: On / Off, enables or disables that controller.
- Global state: filled green dot + "On" / grey dot + "Off".
- No controllers: the list is replaced by the text "No controllers connected".
- "Settings" button is visible but disabled; XCS-10 enables it and adds the navigation.

## Files

```
src/XboxControllerStation.Core/ViewModels/
  ObservableObject.cs           INotifyPropertyChanged base
  ControllerItemViewModel.cs
  MainViewModel.cs
src/XboxControllerStation.Core/Localization/
  AppStrings*.resx              + main window strings
src/XboxControllerStation.App/
  MainWindow.xaml(.cs)          layout, DataContext = MainViewModel
tests/XboxControllerStation.Core.Tests/ViewModels/
  MainViewModelTests.cs
```

View models live in Core: they are plain C# with no WPF dependency, so they are unit-tested in `Core.Tests`.

## View models

### `ControllerItemViewModel`

| Member | Description |
|---|---|
| `int Slot` | 1–4 |
| `bool IsActive` | last active controller |
| `bool IsEnabled` | get: `InputMapper.IsEnabled(slot)`; set: `InputMapper.SetEnabled(slot, value)` |

### `MainViewModel`

`MainViewModel(IControllerSource controllers, InputMapper mapper, EmulationToggle toggle, Action<Action> dispatch)`

| Member | Description |
|---|---|
| `ObservableCollection<ControllerItemViewModel> Controllers` | initialized from `ConnectedSlots`, ordered by slot |
| `bool HasControllers` | `Controllers.Count > 0` |
| `bool IsEmulationEnabled` | initialized from `mapper.IsEmulationEnabled`, updated on `toggle.Toggled` |

- `Connected` → insert a row at the position that keeps slot order (no duplicates).
- `Disconnected` → remove the row.
- `mapper.LastActiveSlotChanged` → `IsActive` is true only for the row of that slot (none when `null`).
- `toggle.Toggled` → update `IsEmulationEnabled`.
- Every handler runs through `dispatch`, because the events arrive on the polling thread. The app passes `Dispatcher.BeginInvoke`; tests pass a synchronous or queued dispatcher.
- Property changes raise `PropertyChanged`; `HasControllers` changes together with the collection.

## Strings

| Key | English | Russian |
|---|---|---|
| `EmulationLabel` | Emulation: | Эмуляция: |
| `StateOn` | On | Вкл |
| `StateOff` | Off | Выкл |
| `ControllerLabel` | Controller | Контроллер |
| `NoControllers` | No controllers connected | Нет подключённых контроллеров |
| `SettingsButton` | Settings | Настройки |

The row title is `ControllerLabel` followed by the slot number ("Controller 1" / "Контроллер 1").

## Tests (TDD)

- initial rows from already connected slots, ordered; `HasControllers`;
- connect adds a row in slot order; connecting an existing slot again adds no duplicate; disconnect removes it; `HasControllers` and `PropertyChanged` follow;
- row `IsEnabled` reflects and changes the mapper state;
- last active slot marks exactly one row; `null` clears all;
- `IsEmulationEnabled` follows Y + A toggles and raises `PropertyChanged`;
- handlers do not touch state until the dispatcher runs them.

## Exceptions from TDD

`MainWindow.xaml` and code-behind — verified manually.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Rows appear / disappear on connect / disconnect | Manual |
| 3 | Switch Off: that controller no longer moves the mouse and Y + A on it is ignored | Manual |
| 4 | Activity indicator follows the controller in use | Manual, two controllers |
| 5 | Global indicator changes on Y + A | Manual |
| 6 | Empty state text with no controllers | Manual |
