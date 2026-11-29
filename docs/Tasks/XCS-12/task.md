# XCS-12: Release build and acceptance testing

## Goal
Produce the v1 release `.exe` and verify it against the PRD.

## PRD references
Section 8 (acceptance criteria 1–15), NFR-1, NFR-3, NFR-6.

## Scope
- Build the single-file self-contained `win-x64` executable.
- Run every PRD acceptance criterion on clean Windows 10 x64 and Windows 11 x64 (no .NET preinstalled), with USB, Bluetooth and Xbox Wireless Adapter connections where available.
- Record results in `docs/Tasks/XCS-12/acceptance-report.md`: criterion, OS, result, notes.
- File a new task for each failed criterion.

## Acceptance criteria
- All 15 PRD acceptance criteria pass on both OS versions, or each failure has its own task.

## Dependencies
XCS-2 – XCS-11.
