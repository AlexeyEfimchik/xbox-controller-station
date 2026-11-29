# XCS-8: Global emulation toggle (Y + A)

## Goal
Let the user turn emulation on and off for all controllers with Y + A.

## PRD references
FR-2.5, FR-3.4, FR-4.1–FR-4.5, FR-4.7.

## Scope
- Global emulation state, always **on** at startup (FR-4.7).
- Y + A pressed together on any controller that is enabled in the list toggles the global state.
- Y + A on a controller disabled in the list is ignored.
- While the global state is off, no mouse actions are produced; only Y + A is processed.
- Turning emulation off releases any mouse button currently held (FR-3.4).
- On toggle:
  - short vibration on the controller where Y + A was pressed;
  - Windows notification with the new state ("Emulation on" / "Emulation off"), text from resource files (XCS-3).
- Holding Y + A toggles once, not repeatedly.
- Expose the global state and a change event for the UI (XCS-9) and tray icon (XCS-11).
- The notification mechanism for an unpackaged WPF app is chosen in the spec; record the decision as an ADR.

## Acceptance criteria
- Unit tests: toggle on Y + A, single toggle while held, ignored on a disabled controller, no actions while off, button release on turning off.
- Manual check: vibration and Windows notification appear on each toggle.

## Dependencies
XCS-3, XCS-5, XCS-7.
