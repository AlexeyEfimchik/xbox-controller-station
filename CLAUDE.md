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
