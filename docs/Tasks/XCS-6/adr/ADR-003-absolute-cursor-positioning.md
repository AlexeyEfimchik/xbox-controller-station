# ADR-003: Absolute cursor positioning and per-monitor DPI awareness

- Status: Accepted
- Date: 2026-11-29
- Task: XCS-6

## Context

The cursor must move by exactly the number of pixels computed by the mapping engine (XCS-7), independent of the Windows "pointer speed" and "enhance pointer precision" settings, so cursor sensitivity 1–10 behaves the same on every PC.

Relative `SendInput` moves (`MOUSEEVENTF_MOVE` without `MOUSEEVENTF_ABSOLUTE`) are scaled by those Windows settings.

Coordinates returned by `GetCursorPos` and `GetSystemMetrics` are virtualized for processes that are not per-monitor DPI aware, so pixel deltas would not match physical pixels on scaled monitors.

## Options

1. Relative `SendInput` moves — affected by pointer speed and acceleration.
2. `SetCursorPos` — exact pixels, but does not go through the input stack, so applications that rely on input events may not see the movement.
3. Absolute `SendInput` moves: read the current position with `GetCursorPos`, add the delta, send `MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE | MOUSEEVENTF_VIRTUALDESK` with coordinates normalized to 0–65535 over the virtual desktop.

## Decision

Option 3. The app manifest declares per-monitor V2 DPI awareness, so all coordinates are physical pixels.

Normalization targets the center of the pixel: `normalized = ((2 * (x - left) + 1) * 65536) / (2 * width)`, which maps back to the same pixel regardless of how Windows rounds.

## Consequences

- Cursor speed does not depend on Windows mouse settings.
- Movement goes through the normal input stack, like a real mouse.
- The target point is clamped to the virtual desktop; Windows keeps the cursor out of gaps between monitors.
- WPF windows of the app render per-monitor DPI aware.
