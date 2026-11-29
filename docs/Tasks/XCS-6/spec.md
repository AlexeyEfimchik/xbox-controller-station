# XCS-6: Spec — Mouse output service

Task: [task.md](task.md)
Decisions: [ADR-003](adr/ADR-003-absolute-cursor-positioning.md)

## Files

```
src/XboxControllerStation.Core/Mouse/
  MouseButton.cs          enum Left, Right
  IMouseOutput.cs         interface consumed by XCS-7
  MouseInput.cs           record struct (MouseInputFlags Flags, int X, int Y, int Data) + [Flags] MouseInputFlags
  IMouseNative.cs         thin Win32 abstraction
  MouseNative.cs          P/Invoke implementation (user32.dll)
  MouseService.cs         IMouseOutput implementation
src/XboxControllerStation.App/app.manifest   + per-monitor V2 DPI awareness
tests/XboxControllerStation.Core.Tests/Mouse/
  FakeMouseNative.cs
  MouseServiceTests.cs
```

## `IMouseOutput`

```csharp
void Move(int dx, int dy);                 // pixels; +x right, +y down
void ButtonDown(MouseButton button);
void ButtonUp(MouseButton button);
void Scroll(int vertical, int horizontal); // wheel units, 120 = one notch; +vertical = up, +horizontal = right
IReadOnlyCollection<MouseButton> HeldButtons { get; }
void ReleaseAll();
```

## `IMouseNative` (thin)

- `(int X, int Y) GetCursorPosition()` — `GetCursorPos`.
- `(int Left, int Top, int Width, int Height) GetVirtualScreen()` — `GetSystemMetrics(SM_XVIRTUALSCREEN, SM_YVIRTUALSCREEN, SM_CXVIRTUALSCREEN, SM_CYVIRTUALSCREEN)`.
- `void Send(ReadOnlySpan<MouseInput> inputs)` — one `SendInput` call.

`MouseNative` implements it with `[LibraryImport]`. `MouseInputFlags` values equal the Win32 `MOUSEEVENTF_*` constants, so the wrapper copies them as is. No logic — exempt from TDD.

## `MouseService : IMouseOutput`

- `MouseService(IMouseNative native)`.
- `Move(dx, dy)`:
  - `(0, 0)` → nothing sent;
  - target = current position + delta, clamped to the virtual screen;
  - sends one input: `Move | Absolute | VirtualDesk`, coordinates normalized per ADR-003.
- `ButtonDown(button)`:
  - already held → nothing sent;
  - otherwise sends `LeftDown` / `RightDown` and adds the button to `HeldButtons`.
- `ButtonUp(button)`:
  - not held → nothing sent;
  - otherwise sends `LeftUp` / `RightUp` and removes the button from `HeldButtons`.
- `Scroll(vertical, horizontal)`:
  - non-zero `vertical` → one `Wheel` input with `Data = vertical`;
  - non-zero `horizontal` → one `HWheel` input with `Data = horizontal`;
  - both zero → nothing sent.
- `ReleaseAll()` — sends the matching up for every held button and clears `HeldButtons`.
- No delays, no click detection (FR-3.2).
- All public members are thread-safe (called from the polling thread and from the UI thread on exit).

## App wiring

- `App` creates `MouseService(new MouseNative())` and calls `ReleaseAll()` on exit.
- Nothing calls it yet (XCS-7).
- `app.manifest` declares `<dpiAwareness>PerMonitorV2</dpiAwareness>` (ADR-003).

## Tests (TDD), with `FakeMouseNative`

- `Move`: zero delta sends nothing; positive/negative delta sends one absolute virtual-desk move; normalized coordinates for the pixel centers of the first pixel, last pixel and a middle pixel; virtual screen with a negative left/top (monitor left of / above primary); target clamped at all four edges.
- `ButtonDown`/`ButtonUp`: left and right flags; held tracking; repeated down sends once; up without down sends nothing.
- `Scroll`: vertical only, horizontal only, both, none.
- `ReleaseAll`: sends ups for all held buttons, nothing when none held, clears `HeldButtons`.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Move, click, double click, right click, drag-select, vertical and horizontal scroll work in Windows | Manual: throwaway console harness that references Core and runs each action after a countdown (not committed) |
| 3 | Cursor moves by exact pixels on a scaled monitor | Manual: harness moves by a known delta and prints the position before/after |
| 4 | Input reaches elevated windows | Manual: run the harness as administrator, click inside Task Manager |
