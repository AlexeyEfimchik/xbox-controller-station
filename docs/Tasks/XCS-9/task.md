# XCS-9: Main window — controller list and global state

## Goal
Show connected controllers and the global emulation state in the main window.

## PRD references
FR-4.6, FR-6.1–FR-6.5, FR-1.3.

## Scope
- Controller list; for each connected controller:
  - slot number 1–4;
  - battery level (wireless controllers);
  - activity indicator that highlights the controller that sent the last signal;
  - on/off switch that enables or disables emulation for that controller.
- The list updates live on connect / disconnect.
- Global emulation state indicator (on / off), updated when Y + A toggles it.
- Navigation to the Settings view (XCS-10).
- All text from resource files (XCS-3).
- MVVM: view models are testable without the UI.

## Acceptance criteria
- Connecting / disconnecting a controller adds / removes its row without a restart.
- The switch disables the controller in the mapping engine.
- The activity indicator follows the last active controller.
- The global state indicator changes on Y + A.

## Dependencies
XCS-3, XCS-5, XCS-7, XCS-8.
