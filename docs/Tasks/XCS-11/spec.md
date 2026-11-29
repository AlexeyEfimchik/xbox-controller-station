# XCS-11: Spec — Window lifecycle and system tray

Task: [task.md](task.md)
Decisions: [ADR-005](adr/ADR-005-tray-icon.md)

## Behavior

| Situation | Result |
|---|---|
| App starts | Main window shown; tray icon shown |
| Window close button (X) | Close dialog: "Minimize" / "Exit" |
| Dialog → Minimize | Window hidden; app and emulation keep running; tray icon stays |
| Dialog → Exit | App exits completely |
| Dialog closed with its X or Esc | Cancel: dialog closes, window stays open |
| Tray icon double-click | Main window shown, restored if minimized, activated |
| Tray icon right-click | Menu with one item: "Exit" → app exits completely |
| Emulation on / off | Tray icon green / grey |
| Window minimize button (_) | Standard minimize to the taskbar |

- The tray icon is visible all the time while the app runs.
- Tray tooltip: the app title.
- Tray texts follow the current language.
- Exit: stops polling, releases held mouse buttons, removes the tray icon, ends the process.

## Files

```
src/XboxControllerStation.App/
  XboxControllerStation.App.csproj   + UseWindowsForms, remove WinForms/Drawing global usings
  App.xaml(.cs)                      + ShutdownMode = OnExplicitShutdown, tray, Exit
  CloseDialog.xaml(.cs)              Minimize / Exit dialog
  Tray/TrayIcon.cs                   NotifyIcon wrapper
  Tray/TrayIconImages.cs             generated on/off icons
  MainWindow.xaml.cs                 close handling
src/XboxControllerStation.Core/Localization/
  AppStrings*.resx                   + dialog and tray strings
```

## Close dialog

- Owner: the main window, centered on it, not resizable, not in the taskbar.
- Title: app title. Message: `CloseDialogMessage`. Buttons: `MinimizeButton` (default), `ExitButton`.
- Returns `Minimize`, `Exit` or `Cancel` (closed with X or Esc).

## Strings

| Key | English | Russian |
|---|---|---|
| `CloseDialogMessage` | Minimize the app to the tray or exit? | Свернуть приложение в трей или выйти? |
| `MinimizeButton` | Minimize | Свернуть |
| `ExitButton` | Exit | Выйти |

`ExitButton` is also the tray menu item.

## Exceptions from TDD

Everything in this task is UI glue (window events, dialog, tray icon) and is verified manually. The only Core change is new strings, covered by the existing resource completeness tests.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Each row of the behavior table | Manual |
| 3 | After Minimize, controllers still control the mouse | Manual |
| 4 | After Exit (dialog or tray), no process remains | Manual: Task Manager |
| 5 | Tray icon changes on Y + A | Manual |
| 6 | Tray texts change with the language | Manual |
