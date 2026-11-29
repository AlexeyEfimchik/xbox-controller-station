# ADR-005: System tray icon implementation

- Status: Accepted
- Date: 2026-11-29
- Task: XCS-11

## Context

FR-8.3–FR-8.7 require a tray icon with double-click, a right-click menu and two visual states. WPF has no tray icon control.

## Options

1. Windows Forms `NotifyIcon` + `ContextMenuStrip` — part of the .NET Windows Desktop runtime, already inside the self-contained `.exe`.
2. Third-party package (for example `H.NotifyIcon.Wpf`) — WPF-styled menus, but an extra dependency.
3. Own `Shell_NotifyIcon` P/Invoke wrapper — no dependency, but message window, menu and icon handling must be written by hand.

## Decision

Option 1. The App project sets `UseWindowsForms` = `true` and removes the implicit global usings `System.Windows.Forms` and `System.Drawing`, so WPF types keep their short names.

Tray icons are drawn at runtime with `System.Drawing` (a simple gamepad shape: green for on, grey for off, the same colors as the main window), so no binary icon files are needed.

## Consequences

- No extra packages.
- The tray menu has the standard Windows Forms look.
- All tray updates run on the UI thread.
