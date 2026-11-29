# XCS-13: Move build docs out of the product README

## Goal
Keep the README shipped in the release focused on users; keep build instructions with the build script.

## Scope
- Move `build-release.ps1` into `scripts/`; it keeps writing `release_{version}/` and `release_{version}.zip` to the repository root.
- Add `scripts/README.md`: prerequisites, build, test, release, release output, version, repository layout.
- Remove build and repository information from the root `README.md` (the file copied into the release).
- Update references to the script path.

## Acceptance criteria
- `.\scripts\build-release.ps1` produces the same release folder and archive as before.
- The `README.md` inside the release contains no build instructions.

## Dependencies
XCS-12.
