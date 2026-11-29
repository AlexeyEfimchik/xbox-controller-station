# XCS-10: Settings view

## Goal
Let the user change the settings from the UI.

## PRD references
FR-7.1–FR-7.5.

## Scope
- Enable the "Settings" button in the main window (XCS-9) and open the Settings view from it.
- Controls for:
  - cursor sensitivity;
  - stick dead zone;
  - scroll speed;
  - interface language (English / Russian).
- Value ranges come from the settings model (XCS-4).
- Changes apply immediately and are saved (XCS-4).
- Changing the language updates all visible text immediately (XCS-3).
- All text from resource files.

## Acceptance criteria
- Each change takes effect at once (cursor, dead zone, scroll, language).
- Values are restored after a restart.

## Dependencies
XCS-3, XCS-4, XCS-7, XCS-9.
