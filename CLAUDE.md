# CLAUDE.md

Xbox Controller Station: a Windows app (.NET 10, WPF) that turns Xbox controllers into a mouse.

## Where things are

| Path | Contents |
|---|---|
| `docs/PRD.md` | Product requirements. The source of truth for scope. |
| `docs/Tasks/TRACKER.md` | All tasks and their statuses. |
| `docs/Tasks/XCS-{N}/task.md` | Task description: goal, scope, acceptance criteria, dependencies. |
| `docs/Tasks/XCS-{N}/spec.md` | Technical spec for the task (created when the task starts). |
| `docs/Tasks/XCS-{N}/adr/ADR-{NNN}-{short-title}.md` | Architecture decision records for the task. |
| `scripts/` | Build scripts and their instructions (`scripts/README.md`). `build-release.ps1` builds the release into `release_{version}/` and `release_{version}.zip`; the version is set in `Directory.Build.props`. |

## Before starting work

1. Open `docs/Tasks/TRACKER.md`. The current task is the one with status `In Progress`.
2. Read everything in `docs/Tasks/XCS-{N}/`: `task.md`, `spec.md`, all files in `adr/`.
3. Read the PRD sections referenced in `task.md`.
4. Do not start a task until all tasks in its "Depends on" column are `Done`.

## Rules

- Do not implement anything outside the PRD and the current task's scope. If something is unclear or missing, ask the user.
- When a task starts, set its status to `In Progress` in `docs/Tasks/TRACKER.md`. When all its acceptance criteria are met, set it to `Done`.
- New tasks get the next free number, a folder `docs/Tasks/XCS-{N}/` with `task.md`, and a row in `docs/Tasks/TRACKER.md`.
- All interface text goes into resource files (EN and RU). No hard-coded strings in code or XAML.
- Never write comments that restate what the code already says (e.g. `// increment counter`, `/// Interaction logic for MainWindow.xaml`). A comment is allowed only to explain *why*: a non-obvious reason, constraint or workaround.

## Build configuration and packages

- Properties shared by all projects (target framework, `Nullable`, `ImplicitUsings`, `DebugType`, etc.) live only in `Directory.Build.props`. Project files contain only what is specific to that project.
- NuGet packages use Central Package Management. Versions live only in `Directory.Packages.props` (`<PackageVersion Include="..." Version="..." />`).
- In a `.csproj`, reference a package without a version: `<PackageReference Include="..." />`. Never put `Version` or `VersionOverride` in a `.csproj`.
- To add or update a package: change `Directory.Packages.props` first, then add the versionless `PackageReference` to the project.

## Test-driven development

All code is written strictly by TDD:

1. **Red:** write a test for the next piece of behavior. Run it and confirm it fails.
2. **Green:** write the minimum code that makes the test pass. Run all tests.
3. **Refactor:** clean up code and tests. All tests stay green.

- Never write production code without a failing test that requires it.
- Tests live in `tests/`, in the test project matching the production project (`XboxControllerStation.Core` → `XboxControllerStation.Core.Tests`).
- A task is not done while any test fails.
- Exceptions (no unit tests; verified manually against the task's acceptance criteria):
  - XAML views and their code-behind;
  - thin wrappers over Win32 APIs (XInput, `SendInput`, etc.) that only forward calls and contain no logic;
  - project and build configuration.
- Everything else — logic in `XboxControllerStation.Core` and view models — has no exceptions.

## Branches

- `develop` is the integration branch. `master` is the release branch.
- Each task is done in its own branch `feature/XCS-{N}`, created from `develop`.
- When the task is done, the branch is merged back into `develop`.
- Do not commit task work directly to `develop` or `master`.

## Commit messages

Format:

```
XCS-{N}: <subject>

<body>
```

- `XCS-{N}` is the task the change belongs to.
- Subject: imperative mood ("Add", "Fix", not "Added"), starts with a capital letter, no trailing period, at most 72 characters including the prefix.
- Body (optional): separated by a blank line, wrapped at 72 characters, explains what and why, not how.
- One logical change per commit.
- Never mention AI, Claude or any assistant. No `Co-Authored-By` or other AI attribution trailers.
