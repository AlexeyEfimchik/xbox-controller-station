# XCS-11: Window lifecycle and system tray

## Goal
Implement close / minimize / exit behavior and the tray icon.

## PRD references
FR-8.1–FR-8.7.

## Scope
- The app starts as a regular window.
- Clicking the window close button shows a dialog: "Minimize" or "Exit".
  - Minimize: hide the window, show the tray icon, emulation keeps running.
  - Exit: close the app completely.
- Tray icon:
  - double-click opens the main window;
  - right-click shows a menu with a single item, "Exit", which closes the app completely;
  - the icon differs for global emulation on and off (FR-8.7).
- On exit, release any held mouse button.
- All text from resource files.
- The tray icon implementation for WPF is chosen in the spec; record the decision as an ADR.

## Acceptance criteria
- Every behavior in FR-8.1–FR-8.7 works as described.
- After Minimize, controllers still control the mouse.
- After Exit, no process remains.

## Dependencies
XCS-3, XCS-8, XCS-9.
