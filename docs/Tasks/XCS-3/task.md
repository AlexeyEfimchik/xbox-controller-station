# XCS-3: Localization infrastructure

## Goal
Make every interface string come from resource files and allow switching between English and Russian at runtime.

## PRD references
FR-7.4, NFR-4.

## Scope
- Resource files: one for English (default), one for Russian.
- A way to bind resource strings in XAML and read them in code.
- A localization service that changes the current language while the app is running and updates all visible text without a restart.
- The service exposes the current language so XCS-4 can save it.
- Rule for all later tasks: no interface text is hard-coded in code or XAML. Windows notification text and tray menu text are included.

## Out of scope
The language selector UI (XCS-10).

## Acceptance criteria
- Switching the language through the service updates all visible strings in the open window.
- No user-visible string literal exists in code or XAML outside resource files.
- Unit tests cover reading strings for both languages.

## Dependencies
XCS-2.
