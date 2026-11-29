# ADR-001: Settings storage location

- Status: Accepted
- Date: 2026-11-29
- Task: XCS-4

## Context

The app ships as a single portable `.exe` (NFR-3) and must save user settings between runs (FR-7.5). The `.exe` can be placed anywhere, including folders the user cannot write to (for example `Program Files`).

## Options

1. `settings.json` next to the `.exe`. Settings travel with the `.exe`, but saving fails when the folder is not writable.
2. `%LocalAppData%\XboxControllerStation\settings.json`. Always writable for the current user; settings stay on the machine when the `.exe` is moved elsewhere.

## Decision

Option 2: `%LocalAppData%\XboxControllerStation\settings.json`.

## Consequences

- Saving works regardless of where the `.exe` is placed.
- Settings are per Windows user and are not carried with the `.exe` to another machine.
- Deleting the `.exe` leaves the settings folder behind.
