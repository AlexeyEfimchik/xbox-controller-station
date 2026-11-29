# Xbox Controller Station

A Windows desktop app that turns Xbox controllers into a mouse. Move the cursor with the left stick, click with X and B, scroll with the right stick — with up to four controllers at once.

## Features

- Detects up to 4 Xbox controllers connected over USB, Bluetooth or the Xbox Wireless Adapter.
- Moves the cursor in exact pixels, independent of the Windows pointer speed and acceleration settings.
- Smooth vertical and horizontal scrolling.
- Turns emulation on and off for all controllers with **Y + A**, with vibration and a Windows notification.
- Per-controller on/off switch and an indicator of the controller used last.
- Adjustable cursor sensitivity, stick dead zone and scroll speed.
- English and Russian interface.
- Runs in the system tray.

## Controls

| Controller | Mouse |
|---|---|
| Left stick | Move the cursor |
| Right stick | Scroll (vertical and horizontal) |
| X | Left button: press to click, press twice to double-click, hold to drag or select |
| B | Right button, the same way |
| Y + A together | Turn emulation on / off for all controllers |

Other buttons are not used.

With several controllers, the most recent action wins: the stick moved last controls the cursor, and every button press or release applies as it arrives.

## Requirements

- Windows 10 (version 2004 or later) or Windows 11, x64.
- No .NET installation needed — the app is a single self-contained `.exe`.

## Running

1. Download and unpack `release_{version}.zip`.
2. Run `XboxControllerStation.App.exe` and confirm the administrator prompt. Administrator rights let the app control elevated windows such as Task Manager.
3. Connect your controllers; they appear in the window.

Closing the window asks whether to minimize the app to the tray or exit. In the tray, double-click the icon to open the window; right-click it to exit. The tray icon is green while emulation is on and grey while it is off.

Settings (sensitivity, dead zone, scroll speed, language) are saved to `%LocalAppData%\XboxControllerStation\settings.json`.

## Building from source

Prerequisites: .NET 10 SDK (the exact version is pinned in `global.json`).

```
dotnet build
dotnet test
```

### Release

```
.\build-release.ps1
```

The script runs the tests, publishes the app in the Release configuration into `release_{version}/` together with `README.md` and `LICENSE`, and packs it into `release_{version}.zip`. The version is set in `Directory.Build.props`. Release folders and archives are excluded from git.

## Repository layout

| Path | Contents |
|---|---|
| `src/XboxControllerStation.App` | WPF application: windows, tray, notifications |
| `src/XboxControllerStation.Core` | Controller polling, input mapping, mouse output, settings, localization, view models |
| `tests/XboxControllerStation.Core.Tests` | Unit tests for Core |
| `docs/PRD.md` | Product requirements |
| `docs/Tasks/` | Task tracker, task specs and architecture decision records |
| `build-release.ps1` | Release build script |

## License

[MIT](LICENSE)
