# XCS-2: Spec — Solution scaffolding and build

Task: [task.md](task.md)

## Repository layout

```
XboxControllerStation.slnx
global.json
.gitignore
README.md
src/
  XboxControllerStation.App/          WPF application, entry point
  XboxControllerStation.Core/         Class library, non-UI logic
tests/
  XboxControllerStation.Core.Tests/   xUnit tests for Core
```

## SDK

- `global.json` pins the .NET 10 SDK: `"version": "10.0.404"`, `"rollForward": "latestFeature"`.
  Reason: other SDKs (for example 11.x) may be installed; the build must always use .NET 10.

## Solution

- Format: `.slnx`.
- Contains all three projects.

## Projects

| Project | Type | Target framework | References |
|---|---|---|---|
| `XboxControllerStation.App` | WPF app (`OutputType` = `WinExe`, `UseWPF` = `true`) | `net10.0-windows` | Core |
| `XboxControllerStation.Core` | Class library | `net10.0-windows` | — |
| `XboxControllerStation.Core.Tests` | xUnit test project | `net10.0-windows` | Core |

Common settings for all projects live in `Directory.Build.props`: `TargetFramework` = `net10.0-windows`, `Nullable` = `enable`, `ImplicitUsings` = `enable`, `DebugType` = `embedded`.

`DebugType` = `embedded`: debug symbols are stored inside the assemblies, so the publish folder has no `.pdb` files and stack traces keep line numbers.

Package versions are managed centrally in `Directory.Packages.props` (Central Package Management). Project files reference packages without versions.

Core targets `net10.0-windows` because its later code (XInput, `SendInput`) is Windows-only.

## Application

- `app.manifest` with `<requestedExecutionLevel level="requireAdministrator" uiAccess="false" />`, referenced through `ApplicationManifest` in the App project.
- `App.xaml` starts an empty `MainWindow`.
- No user-visible text in XCS-2. The window title and all other text come from resource files in XCS-3.

## Publish

- Publish profile `src/XboxControllerStation.App/Properties/PublishProfiles/win-x64.pubxml`:
  - `RuntimeIdentifier` = `win-x64`
  - `SelfContained` = `true`
  - `PublishSingleFile` = `true`
  - `IncludeNativeLibrariesForSelfExtract` = `true` (WPF native libraries go inside the single `.exe`)
  - `PublishTrimmed` = `false` (WPF does not support trimming)
  - `Configuration` = `Release`
- Command:
  ```
  dotnet publish src/XboxControllerStation.App -p:PublishProfile=win-x64
  ```
- Output: one `XboxControllerStation.App.exe` in the profile's publish folder.

## Tests

- xUnit, from the SDK 10 `dotnet new xunit` template.
- The template placeholder test is removed. No tests exist in XCS-2.
- `dotnet test` from the repository root must exit with code 0 when there are no tests.

## Other files

- `.gitignore`: from `dotnet new gitignore`.
- `README.md`: prerequisites (.NET 10 SDK), build, test and publish commands, where the published `.exe` appears.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Build succeeds | `dotnet build` from the repository root |
| 2 | Tests succeed | `dotnet test` from the repository root |
| 3 | Single `.exe` is produced | Run the publish command; the publish folder contains one `.exe` |
| 4 | UAC prompt at start | Run the `.exe`; Windows shows a UAC elevation prompt |
| 5 | Empty main window opens | Accept UAC; an empty window appears |
| 6 | Runs without .NET installed | Manual: run the `.exe` on clean Windows 10 x64 and Windows 11 x64 VMs (done by the user) |
