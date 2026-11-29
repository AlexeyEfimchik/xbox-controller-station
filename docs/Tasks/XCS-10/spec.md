# XCS-10: Spec — Settings view

Task: [task.md](task.md)

## Layout

The Settings view replaces the content of the main window; "Back" returns to the controller list.

```
+------------------------------------------+
| Xbox Controller Station          _  X    |
+------------------------------------------+
|  [← Back]   Settings                     |
|------------------------------------------|
|  Cursor sensitivity        5             |
|  1 ----------o---------- 10              |
|                                          |
|  Stick dead zone           24%           |
|  0% ------o------------- 50%             |
|                                          |
|  Scroll speed              5             |
|  1 ----------o---------- 10              |
|                                          |
|  Language        [ English        v ]    |
+------------------------------------------+
```

- Sliders snap to whole values; ranges come from `AppSettings` constants.
- Every change is applied and saved immediately; there is no Save button.
- Language names are shown in their own language ("English", "Русский") regardless of the current UI language.

## Files

```
src/XboxControllerStation.Core/ViewModels/
  RelayCommand.cs             ICommand implementation
  SettingsViewModel.cs
  MainViewModel.cs            + navigation
src/XboxControllerStation.Core/Localization/
  AppStrings*.resx            + settings strings
src/XboxControllerStation.App/
  MainWindow.xaml(.cs)        + Settings view, enabled Settings button
tests/XboxControllerStation.Core.Tests/ViewModels/
  RelayCommandTests.cs
  SettingsViewModelTests.cs
  MainViewModelTests.cs       + navigation tests
```

## `SettingsViewModel`

`SettingsViewModel(SettingsService settings, LocalizationService localization)`

| Member | Description |
|---|---|
| `int CursorSensitivity` | get from `settings.Current`; set → `settings.Update(Current with { CursorSensitivity = value })` |
| `int DeadZonePercent` | same pattern |
| `int ScrollSpeed` | same pattern |
| `int MinCursorSensitivity`, `MaxCursorSensitivity`, `MinDeadZonePercent`, `MaxDeadZonePercent`, `MinScrollSpeed`, `MaxScrollSpeed` | from `AppSettings` constants |
| `IReadOnlyList<LanguageOption> Languages` | English, Russian; `LanguageOption(Language Language, string DisplayName)` |
| `Language SelectedLanguage` | get: `localization.CurrentLanguage`; set → `localization.SetLanguage(value)` (the app already saves language changes, XCS-4) |

- `settings.Changed` → `PropertyChanged` for the three numeric properties.
- `localization.LanguageChanged` → `PropertyChanged` for `SelectedLanguage`.

## `MainViewModel` changes

- Constructor takes `SettingsViewModel settings` (last parameter before `dispatch`).
- `SettingsViewModel Settings { get; }`.
- `bool IsSettingsOpen` — `false` at start.
- `ICommand OpenSettingsCommand` → `IsSettingsOpen = true`.
- `ICommand CloseSettingsCommand` → `IsSettingsOpen = false`.

## `RelayCommand`

`RelayCommand(Action execute)`: `CanExecute` always `true`, `Execute` runs the action. `CanExecuteChanged` is never raised.

## Strings

| Key | English | Russian |
|---|---|---|
| `SettingsTitle` | Settings | Настройки |
| `BackButton` | ← Back | ← Назад |
| `CursorSensitivityLabel` | Cursor sensitivity | Чувствительность курсора |
| `DeadZoneLabel` | Stick dead zone | Мёртвая зона стика |
| `ScrollSpeedLabel` | Scroll speed | Скорость прокрутки |
| `LanguageLabel` | Language | Язык |
| `LanguageEnglish` | English | English |
| `LanguageRussian` | Русский | Русский |

## Tests (TDD)

`RelayCommandTests`: executes the action; `CanExecute` is true.

`SettingsViewModelTests` (settings file in a temporary folder):
- initial values from the saved settings;
- setting each numeric property updates `SettingsService.Current`, saves it and raises `PropertyChanged`;
- range properties equal the `AppSettings` constants;
- `Languages` = English "English", Russian "Русский";
- `SelectedLanguage` reflects and changes the localization language; raises `PropertyChanged` when the language changes.

`MainViewModelTests`:
- `IsSettingsOpen` false at start; open / close commands switch it and raise `PropertyChanged`;
- `Settings` is the passed view model.

## Exceptions from TDD

XAML and code-behind — verified manually.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Settings button opens the view, Back returns | Manual |
| 3 | Cursor sensitivity, dead zone and scroll speed take effect at once | Manual with a controller |
| 4 | Switching language updates all text at once | Manual |
| 5 | Values and language are restored after restart | Manual |
