# XCS-5: Spec — Controller detection and state polling

Task: [task.md](task.md)
Decisions: [ADR-002](adr/ADR-002-controller-polling-thread.md)

## Parameters

| Parameter | Value |
|---|---|
| Polling interval | 8 ms (~125 Hz) |
| Vibration | 200 ms, 50% strength on both motors |

## Files

```
src/XboxControllerStation.Core/Controllers/
  IXInput.cs                 thin XInput abstraction (raw data)
  XInputNative.cs            P/Invoke implementation (xinput1_4.dll)
  ControllerButtons.cs       [Flags] A, B, X, Y
  StickPosition.cs           record struct (double X, double Y), each in [-1, 1]
  ControllerState.cs         record struct (Buttons, LeftStick, RightStick)
  IControllerSource.cs       interface consumed by XCS-7, XCS-8, XCS-9
  ControllerService.cs       detection, state conversion, vibration
  ControllerPoller.cs        background polling thread (ADR-002)
tests/XboxControllerStation.Core.Tests/Controllers/
  FakeXInput.cs
  ControllerServiceTests.cs
```

## `IXInput` (raw, thin)

- `bool TryGetState(int userIndex, out RawGamepad gamepad)` — `false` when no controller in that index.
- `void SetVibration(int userIndex, ushort leftMotor, ushort rightMotor)`.
- `RawGamepad` = buttons (`ushort`) and four stick axes (`short`), as returned by XInput.

`XInputNative` implements it with `XInputGetState` and `XInputSetState` from `xinput1_4.dll`, using `[LibraryImport]`. No logic — exempt from TDD.

## `IControllerSource`

```csharp
event EventHandler<int>? Connected;                         // slot
event EventHandler<int>? Disconnected;                      // slot
event EventHandler<ControllerStateEventArgs>? StatePolled;  // slot + state, every poll for every connected controller
IReadOnlyList<int> ConnectedSlots { get; }                  // ordered ascending
void Vibrate(int slot);
```

`StatePolled` fires on every poll (not only on change), so XCS-7 can move the cursor while a stick is held still.

## `ControllerService : IControllerSource`

- `ControllerService(IXInput xinput, TimeProvider time)`.
- `void Poll()` — one polling pass over XInput indexes 0–3 (slots 1–4):
  - newly connected → add to `ConnectedSlots`, raise `Connected`;
  - newly disconnected → remove from `ConnectedSlots`, raise `Disconnected`;
  - for every connected controller → raise `StatePolled` with the converted state.
- State conversion:
  - buttons: `A` = `0x1000`, `B` = `0x2000`, `X` = `0x4000`, `Y` = `0x8000`; other buttons ignored;
  - axes: `value / 32767.0`, clamped to [-1, 1]; Y is positive up, as in XInput.
- `Vibrate(slot)`:
  - ignored if the slot is not connected;
  - sets both motors to 50% (`32767`), then sets them to 0 after 200 ms (through `TimeProvider`);
  - a repeated call restarts the 200 ms period.

## `ControllerPoller`

- `ControllerPoller(ControllerService service)`; `Start()`, `Stop()`, `IDisposable`.
- Dedicated background thread (`IsBackground = true`) calling `service.Poll()` every 8 ms, scheduled with `Stopwatch` (ADR-002).
- `timeBeginPeriod(1)` on start, `timeEndPeriod(1)` on stop.
- An exception from a single poll does not stop polling.
- Thin infrastructure — exempt from TDD.

## App wiring

- `App` creates `ControllerService` (with `XInputNative` and `TimeProvider.System`) and `ControllerPoller`, starts polling on startup and stops it on exit.
- Nothing consumes the events yet (XCS-7, XCS-8, XCS-9).

## Tests (TDD), with `FakeXInput` and `FakeTimeProvider`

- no controllers → no events, empty `ConnectedSlots`;
- controller appears → `Connected` with slot 1–4 matching index 0–3, listed in `ConnectedSlots`;
- controller stays connected → `Connected` raised once;
- controller disappears → `Disconnected`, removed from `ConnectedSlots`;
- four controllers → four slots in ascending order;
- `StatePolled` raised on every poll for each connected controller, also when the state did not change;
- buttons A/B/X/Y mapped; other button bits ignored;
- stick axes normalized, -32768 clamped to -1;
- `Vibrate` sets 50% on both motors and stops after 200 ms; repeated call restarts the period; disconnected slot ignored.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Real controllers are detected, connect/disconnect reported, buttons and sticks read, vibration works | Manual: a throwaway console harness that references Core, prints events and calls `Vibrate` (not committed). End-to-end through UI in XCS-9. |
| 3 | Polling interval ~8 ms | Manual: harness measures the time between `StatePolled` events |
