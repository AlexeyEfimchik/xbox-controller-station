# ADR-004: Windows notifications from an unpackaged WPF app

- Status: Accepted
- Date: 2026-11-29
- Task: XCS-8

## Context

FR-4.5 requires a Windows notification when emulation is toggled. The app is a portable, unpackaged, single-file `.exe` (NFR-3) running as administrator. WPF has no notification API of its own.

## Options

1. Tray balloon (`NotifyIcon.ShowBalloonTip`) — requires a visible tray icon, which exists only while the app is minimized (FR-8.3), and pulls in WinForms.
2. Windows App SDK `AppNotificationManager` — requires the Windows App SDK runtime, which does not fit a single self-contained `.exe`.
3. `CommunityToolkit.WinUI.Notifications` — works unpackaged, but the package is archived.
4. WinRT `Windows.UI.Notifications.ToastNotificationManager` directly, with an AppUserModelID registered for the current user.

## Decision

Option 4.

- The App project targets `net10.0-windows10.0.19041.0` to get the WinRT projections.
- On first use the app registers the AppUserModelID `XboxControllerStation` under `HKCU\Software\Classes\AppUserModelId\XboxControllerStation` with `DisplayName` = the localized app title. This is what lets an unpackaged app show toasts.
- Each toast uses the same `Tag`/`Group`, so a new toggle replaces the previous notification instead of stacking them.
- A failure to show a notification is ignored: it never affects emulation.

## Consequences

- No extra packages; works from the single `.exe`.
- The app writes one registry key per user.
- Minimum Windows version for the App project: Windows 10 2004 (build 19041), inside the PRD range (Windows 10/11).
