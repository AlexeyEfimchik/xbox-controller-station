# XCS-8: Spec — Global emulation toggle (Y + A)

Task: [task.md](task.md)
Decisions: [ADR-004](adr/ADR-004-windows-notifications.md)

## Files

```
src/XboxControllerStation.Core/Mapping/
  InputMapper.cs            + global emulation switch
  EmulationToggle.cs        Y + A detection
src/XboxControllerStation.Core/Localization/
  AppStrings*.resx          + notification strings
src/XboxControllerStation.App/Notifications/
  ToastNotifier.cs          WinRT toast (ADR-004)
tests/XboxControllerStation.Core.Tests/Mapping/
  InputMapperTests.cs       + global switch tests
  EmulationToggleTests.cs
```

## `InputMapper` changes

```csharp
bool IsEmulationEnabled { get; }           // true at startup (FR-4.7)
void SetEmulationEnabled(bool enabled);
```

- Turning off:
  - releases every held mouse button (`ButtonUp` for each of `IMouseOutput.HeldButtons`);
  - clears all per-slot state and stick ownership;
  - from now on all `StatePolled` events are ignored: no moves, scrolls, clicks or last-active changes.
- Turning on: the next state of every slot is a baseline (a button held at that moment does not click).
- Setting the current value again does nothing.

## `EmulationToggle`

`EmulationToggle(IControllerSource controllers, InputMapper mapper)`

- Subscribes to `StatePolled`, `Connected`, `Disconnected`.
- Per slot, tracks whether Y and A are both held.
- The combination **becomes** held (Y + A both down now, not both down in that slot's previous state) → toggle:
  - ignored if `mapper.IsEnabled(slot)` is `false`;
  - `mapper.SetEmulationEnabled(!mapper.IsEmulationEnabled)`;
  - `controllers.Vibrate(slot)`;
  - raises `Toggled` with the new state.
- Holding Y + A does not toggle again; one of them must be released first.
- The first state after connect is a baseline: Y + A already held at that moment does not toggle.
- Works regardless of the global state (it is the only input processed while emulation is off).

```csharp
event EventHandler<bool>? Toggled;          // new state; raised on the polling thread
```

UI (XCS-9) and tray (XCS-11) read `InputMapper.IsEmulationEnabled` and subscribe to `Toggled`.

## Notification strings

| Key | English | Russian |
|---|---|---|
| `EmulationOnNotification` | Emulation on | Эмуляция включена |
| `EmulationOffNotification` | Emulation off | Эмуляция выключена |

## App

- App project target framework: `net10.0-windows10.0.19041.0` (ADR-004), set in the App `.csproj`.
- `ToastNotifier.Show(string title, string text)`:
  - registers the AppUserModelID on first call (ADR-004);
  - shows a toast with the title and text, `Tag`/`Group` fixed so the latest replaces the previous one;
  - swallows exceptions (notifications never affect emulation).
- `App` creates `EmulationToggle` and on `Toggled` shows a toast: title `AppTitle`, text `EmulationOnNotification` / `EmulationOffNotification` in the current language.
- `ToastNotifier` and wiring are thin — exempt from TDD.

## Tests (TDD)

`InputMapperTests`:
- emulation enabled by default;
- turning off releases held buttons;
- while off: no moves, scrolls, clicks, last-active changes;
- turning on: a button held at that moment does not click; movement resumes.

`EmulationToggleTests`:
- Y + A pressed → toggles off, vibrates that slot, raises `Toggled(false)`; pressed again after release → toggles on;
- Y + A held over many polls → toggles once;
- Y then A (A pressed while Y held) → toggles; A then Y → toggles;
- only Y or only A → nothing;
- disabled slot → ignored, no vibration;
- Y + A held at connect → no toggle;
- toggle while emulation is off works (turns it on).

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Y + A turns emulation off and on, controller vibrates, notification appears with the right text | Manual: run the app |
| 3 | While off, sticks and X/B do nothing | Manual |
| 4 | Y + A on a controller disabled in the list does nothing | Manual in XCS-9 (the switch UI appears there) |
