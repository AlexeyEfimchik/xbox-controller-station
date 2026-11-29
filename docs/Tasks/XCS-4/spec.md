# XCS-4: Spec — Settings model and persistence

Task: [task.md](task.md)
Decisions: [ADR-001](adr/ADR-001-settings-storage-location.md)

## Settings

| Setting | Type | Range | Default |
|---|---|---|---|
| `CursorSensitivity` | int | 1–10 | 5 |
| `DeadZonePercent` | int | 0–50 (% of full stick deflection) | 24 |
| `ScrollSpeed` | int | 1–10 | 5 |
| `Language` | `Language` | English, Russian | English |

- Cursor sensitivity and scroll speed are user-facing scales. The actual cursor and scroll speed for each step is defined in XCS-7.
- Default dead zone 24% ≈ Microsoft's recommended `XINPUT_GAMEPAD_LEFT_THUMB_DEADZONE` (7849 of 32767).
- Nothing else is stored. Per-controller switches and the global emulation state are not saved (FR-4.7).

## Files

```
src/XboxControllerStation.Core/Settings/
  AppSettings.cs
  SettingsStore.cs
  SettingsService.cs
tests/XboxControllerStation.Core.Tests/Settings/
  AppSettingsTests.cs
  SettingsStoreTests.cs
  SettingsServiceTests.cs
```

## `AppSettings`

- Immutable `record` with the four settings above.
- `static AppSettings Default`.
- Range constants: `MinCursorSensitivity`, `MaxCursorSensitivity`, `MinDeadZonePercent`, `MaxDeadZonePercent`, `MinScrollSpeed`, `MaxScrollSpeed`.
- `AppSettings Normalize()` — returns a copy where every out-of-range value (or undefined `Language` value) is replaced by its default. Valid values are kept.

## `SettingsStore`

- `SettingsStore(string filePath)`.
- `static string DefaultFilePath` = `%LocalAppData%\XboxControllerStation\settings.json` (ADR-001).
- File format: JSON, camelCase property names, `Language` as a string:
  ```json
  {
    "cursorSensitivity": 5,
    "deadZonePercent": 24,
    "scrollSpeed": 5,
    "language": "English"
  }
  ```
- `AppSettings Load()`:
  - file missing, empty, unreadable or not valid JSON for the model → `AppSettings.Default`;
  - a property missing from the file → default for that property;
  - parsed values are passed through `Normalize()`.
  - Never throws.
- `bool Save(AppSettings settings)`:
  - creates the folder if needed;
  - writes to a temporary file in the same folder, then replaces the target, so a crash during save does not corrupt the existing file;
  - returns `false` on I/O or access errors instead of throwing, so the app keeps running.

## `SettingsService`

- `SettingsService(SettingsStore store)` — loads settings on construction.
- `AppSettings Current { get; }`.
- `void Update(AppSettings settings)`:
  - normalizes the value;
  - if equal to `Current` → nothing happens;
  - otherwise sets `Current`, saves through the store and raises `Changed`.
- `event EventHandler<AppSettings>? Changed` — for XCS-7 (apply sensitivity, dead zone, scroll speed immediately) and XCS-10.

## App wiring

- At startup, `App` creates `SettingsService` with `SettingsStore.DefaultFilePath`.
- `LocalizationService` is created with `Settings.Current.Language`.
- On `LocalizationService.LanguageChanged`, the app calls `Settings.Update(Settings.Current with { Language = language })`.

## Tests (TDD)

`AppSettingsTests`:
- defaults match the table;
- `Normalize` keeps valid values, including range boundaries;
- `Normalize` replaces each out-of-range value with its default, independently of the others;
- `Normalize` replaces an undefined `Language` value with English.

`SettingsStoreTests` (temporary folder per test):
- missing file → defaults;
- save then load → same values;
- empty file / invalid JSON → defaults;
- missing property → default for that property;
- out-of-range values in the file → defaults for those values;
- save creates the missing folder;
- save to an impossible path → returns `false`, does not throw.

`SettingsServiceTests`:
- `Current` contains the loaded values;
- `Update` with new values saves them and raises `Changed`;
- `Update` with equal values neither saves nor raises `Changed`;
- `Update` normalizes out-of-range values.

## Exceptions from TDD

App wiring — verified manually.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | App starts with missing or corrupted `settings.json` | Manual: delete the file / write garbage into it, start the app, the window opens |
| 3 | Values restored after restart | Covered by unit tests here; end-to-end check through the UI in XCS-10, where the settings view appears |
