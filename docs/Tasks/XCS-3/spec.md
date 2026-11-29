# XCS-3: Spec — Localization infrastructure

Task: [task.md](task.md)

## Overview

Strings live in `.resx` files in Core. A `LocalizationService` in Core returns strings for the current language and notifies listeners when the language changes. WPF binds to the service through its indexer, so all bound text updates without a restart.

## Files

```
src/XboxControllerStation.Core/Localization/
  Language.cs                 enum Language { English, Russian }
  AppStrings.cs               string keys + ResourceManager for the app strings
  AppStrings.resx             English (neutral) strings
  AppStrings.ru.resx          Russian strings
  LocalizationService.cs
src/XboxControllerStation.App/Localization/
  LocExtension.cs             XAML markup extension {loc:Loc Key}
tests/XboxControllerStation.Core.Tests/Localization/
  TestStrings.resx            test-only strings, English
  TestStrings.ru.resx         test-only strings, Russian
  LocalizationServiceTests.cs
  AppStringsTests.cs
```

## Core

### `Language`

`enum Language { English, Russian }`. English maps to culture `en`, Russian to `ru`.

### `AppStrings`

- `public static ResourceManager ResourceManager` for `AppStrings.resx`.
- One `public const string` per key, value equal to its name: `public const string AppTitle = nameof(AppTitle);`.
- Code and XAML refer to strings only through these keys.

### `LocalizationService`

- Implements `INotifyPropertyChanged`.
- `LocalizationService(ResourceManager resources, Language initialLanguage = Language.English)`. The resource manager is injected so tests can use their own resources.
- `Language CurrentLanguage { get; }`.
- `void SetLanguage(Language language)`:
  - same language → nothing happens, no events;
  - different language → updates `CurrentLanguage`, raises `PropertyChanged` for `CurrentLanguage` and for `Item[]` (WPF re-reads every indexer binding on `Item[]`), then raises `LanguageChanged`.
- `event EventHandler<Language>? LanguageChanged` — for code that reads strings imperatively (notifications, tray menu) and for XCS-4 to save the language.
- `string this[string key]` — string for `key` in the current language. Unknown key → `KeyNotFoundException`.
- The service does not change `CultureInfo.CurrentUICulture` or any other global state.

## App

- `App` exposes one service instance: `public static LocalizationService Localization { get; }`, created with `AppStrings.ResourceManager`. XCS-4 will pass the saved language.
- `LocExtension` (`{loc:Loc AppTitle}`) returns a one-way `Binding` to `Localization[key]`.
- Code reads strings as `App.Localization[AppStrings.Key]`.
- `MainWindow.Title` = `{loc:Loc AppTitle}`.

## Strings added in this task

| Key | English | Russian |
|---|---|---|
| `AppTitle` | Xbox Controller Station | Xbox Controller Station |

Other strings are added by the tasks that need them.

## Tests (TDD)

`LocalizationServiceTests` (with `TestStrings`, whose values differ between languages):
- default language is English;
- indexer returns English strings by default;
- indexer returns Russian strings after `SetLanguage(Russian)` and English again after switching back;
- initial language from the constructor is used;
- `SetLanguage` with a new language raises `PropertyChanged` for `CurrentLanguage` and `Item[]` and raises `LanguageChanged` with the new language;
- `SetLanguage` with the current language raises nothing;
- unknown key throws `KeyNotFoundException`.

`AppStringsTests`:
- every key constant in `AppStrings` has a non-empty value in English and in Russian (Russian checked without fallback to English);
- every key in the `.resx` files has a matching constant in `AppStrings`.

## Exceptions from TDD

`LocExtension`, `App` wiring and XAML — verified manually.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Window title comes from resources | Run the app; title is "Xbox Controller Station" |
| 3 | No hard-coded user-visible strings | Review code and XAML |
| 4 | Russian resources are in the single `.exe` | Publish; no `ru/` folder next to the `.exe` |
| 5 | Visible text updates on language switch | WPF re-reads indexer bindings on `Item[]` (covered by tests). End-to-end check through the UI is done in XCS-10, where the language selector appears. |
