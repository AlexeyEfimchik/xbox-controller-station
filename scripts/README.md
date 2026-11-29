# Building Xbox Controller Station

## Prerequisites

- Windows 10 or 11, x64
- .NET 10 SDK — the exact version is pinned in `global.json`
- PowerShell 5.1 or later (included in Windows)

## Build and test

From the repository root:

```
dotnet build
dotnet test
```

## Release

From the repository root:

```
.\scripts\build-release.ps1
```

If script execution is blocked by the execution policy:

```
powershell -ExecutionPolicy Bypass -File .\scripts\build-release.ps1
```

The script:

1. Reads the product version from `Directory.Build.props` (`<Version>`).
2. Runs the unit tests and stops if any fail.
3. Publishes the app in the Release configuration as a single self-contained `win-x64` executable into `release_{version}/` in the repository root.
4. Copies the root `README.md` and `LICENSE` into that folder.
5. Packs the folder into `release_{version}.zip` in the repository root.

An existing folder or archive of the same version is replaced. Release folders and archives are excluded from git.

Result:

```
release_1.0.0/
  XboxControllerStation.App.exe
  README.md
  LICENSE
release_1.0.0.zip
```

To release a new version, change `<Version>` in `Directory.Build.props` and run the script.

## Repository layout

| Path | Contents |
|---|---|
| `src/XboxControllerStation.App` | WPF application: windows, tray, notifications |
| `src/XboxControllerStation.Core` | Controller polling, input mapping, mouse output, settings, localization, view models |
| `tests/XboxControllerStation.Core.Tests` | Unit tests for Core |
| `docs/PRD.md` | Product requirements |
| `docs/Tasks/` | Task tracker, task specs and architecture decision records |
| `scripts/` | Build scripts |
