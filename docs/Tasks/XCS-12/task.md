# XCS-12: Release packaging and project docs

## Goal
Make the product easy to build, package and reuse.

## Scope
- Product version `1.0.0`, defined once in `Directory.Build.props`.
- `build-release.ps1` in the repository root:
  - reads the version from the build;
  - runs the unit tests and stops if any fail;
  - publishes the app in the Release configuration into `release_{version}/` (single self-contained `.exe`);
  - copies `README.md` and `LICENSE` into that folder;
  - packs the folder into `release_{version}.zip`;
  - replaces an existing folder or archive of the same version.
- `.gitignore` excludes `release_*/` and `release_*.zip`.
- `README.md` in the repository root: what the product does, controls, requirements, how to run, build and release, repository layout, license.
- `LICENSE`: MIT.

## Acceptance criteria
- Running `.\build-release.ps1` produces `release_1.0.0/` with the `.exe`, `README.md`, `LICENSE`, and `release_1.0.0.zip` with the same content.
- `git status` does not show the release folder or archive.

## Dependencies
XCS-2.
