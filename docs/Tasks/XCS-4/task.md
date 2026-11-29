# XCS-4: Settings model and persistence

## Goal
Store the user settings and restore them at startup.

## PRD references
FR-7.1, FR-7.2, FR-7.3, FR-7.4, FR-7.5, FR-4.7.

## Scope
- Settings model with exactly these values:
  - cursor sensitivity;
  - stick dead zone;
  - scroll speed;
  - interface language (EN / RU).
- Default value and valid range for each numeric setting.
- Load at startup, save on change.
- If the settings file is missing or invalid, use defaults and keep the app running.
- Per-controller switches and the global emulation state are **not** saved (FR-4.7).
- The storage location must work for a portable single `.exe` (NFR-3). Choose it in the spec; record the decision as an ADR.

## Out of scope
The settings UI (XCS-10).

## Acceptance criteria
- Changed values are restored after a restart.
- A missing or corrupted settings file results in defaults, without a crash.
- Unit tests cover load, save, defaults and invalid input.

## Dependencies
XCS-2.
