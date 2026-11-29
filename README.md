# Xbox Controller Station

Windows desktop app that turns Xbox controllers into a mouse. Requirements: [docs/PRD.md](docs/PRD.md).

## Prerequisites

- Windows 10 or 11, x64
- .NET 10 SDK (the version is pinned in `global.json`)

## Build

```
dotnet build
```

## Test

```
dotnet test
```

## Publish

```
dotnet publish src/XboxControllerStation.App -p:PublishProfile=win-x64
```

Output: `src/XboxControllerStation.App/bin/Release/net10.0-windows/win-x64/publish/XboxControllerStation.App.exe` — a single self-contained executable that runs without .NET installed. It requests administrator rights at start.

## Repository layout

| Path | Contents |
|---|---|
| `src/XboxControllerStation.App` | WPF application |
| `src/XboxControllerStation.Core` | Non-UI logic |
| `tests/XboxControllerStation.Core.Tests` | Unit tests for Core |
| `docs/` | PRD and tasks |
