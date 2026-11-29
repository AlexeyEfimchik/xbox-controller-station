# XCS-2: Solution scaffolding and build

## Goal
Create the .NET solution that all later tasks build on, with the build and publish settings the PRD requires.

## PRD references
NFR-1, NFR-2, NFR-3, NFR-6, section 7.

## Scope
- .NET 10 solution with:
  - a WPF application project (UI, entry point);
  - a class library for non-UI logic (controller polling, input mapping, settings), so it can be unit-tested without WPF;
  - a unit test project for the class library.
- Target platform: Windows x64 only.
- Application manifest with `requireAdministrator`, so UAC elevation is requested at every start.
- Publish profile: single-file, self-contained, `win-x64`. The output runs on a machine without .NET installed.
- `.gitignore` for .NET / Visual Studio artifacts.
- `README.md`: how to build, run tests and publish.

## Out of scope
Any product functionality.

## Acceptance criteria
- `dotnet build` and `dotnet test` succeed from the repository root.
- Publishing produces one `.exe` that starts an empty main window on Windows 10 x64 and Windows 11 x64 without .NET preinstalled.
- Starting the `.exe` shows a UAC elevation prompt.

## Dependencies
None.
