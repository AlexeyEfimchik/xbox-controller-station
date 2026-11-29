# XCS-7: Spec — Input mapping engine

Task: [task.md](task.md)

## Parameters

| Parameter | Value |
|---|---|
| Max cursor speed (full deflection) | `200 × CursorSensitivity` px/s (1 → 200, 5 → 1000, 10 → 2000) |
| Max scroll speed (full deflection) | `2 × ScrollSpeed` notches/s (1 → 2, 5 → 10, 10 → 20); 1 notch = 120 wheel units |
| Response curve | quadratic for both: speed = max × deflection² |
| Dead zone | radial, `DeadZonePercent` of full deflection, same for both sticks |
| Max time step | 50 ms (a longer gap between polls is treated as 50 ms, so a stall never causes a jump) |

## Files

```
src/XboxControllerStation.Core/Mapping/
  InputMapper.cs
tests/XboxControllerStation.Core.Tests/Mapping/
  FakeControllerSource.cs
  FakeMouseOutput.cs
  InputMapperTests.cs
```

## `InputMapper`

`InputMapper(IControllerSource controllers, IMouseOutput mouse, Func<AppSettings> settings, TimeProvider time)`

Subscribes to `Connected`, `Disconnected` and `StatePolled`. Settings are read on every poll, so changes apply immediately.

### Public API

```csharp
bool IsEnabled(int slot);              // true by default
void SetEnabled(int slot, bool enabled);
int? LastActiveSlot { get; }
event EventHandler<int?>? LastActiveSlotChanged;
```

### Stick processing (both sticks)

- Magnitude `m` = length of (X, Y), capped at 1. Dead zone `d` = `DeadZonePercent / 100`.
- `m ≤ d` → stick is **inactive**.
- Otherwise **active**, deflection `s = (m − d) / (1 − d)`, direction = (X, Y) / m.

### Time step

- Per slot, the time since that slot's previous `StatePolled` (from `TimeProvider`), capped at 50 ms.
- First poll of a slot (after connect or enable) has a time step of 0.

### Cursor (left stick)

- **Owner** = the slot whose left stick became active most recently among the slots whose left stick is active now. Other slots' left sticks are ignored.
- When the owner's stick becomes inactive, the next most recently activated still-active stick becomes the owner.
- On the owner's poll: velocity = direction × `200 × CursorSensitivity` × s² px/s; Y is inverted (stick up = cursor up). Displacement = velocity × time step plus the fractional remainder from the previous poll; the integer part is sent with `IMouseOutput.Move`, the fraction is kept.
- The remainder is cleared when the owner changes or no stick is active.

### Scroll (right stick)

- Ownership works the same way as for the cursor, independently of it.
- Rate = direction × `2 × ScrollSpeed × 120` × s² wheel units/s. Stick up = scroll up (positive vertical), stick right = scroll right (positive horizontal).
- Integer units are sent with `IMouseOutput.Scroll`, fractions are kept per axis, cleared like the cursor remainder.

### Buttons

- Edges are detected per slot against that slot's previous state.
- The first state after connect or enable is a baseline: it produces no edges (a button already held at that moment does not click).
- X pressed → `ButtonDown(Left)`; X released → `ButtonUp(Left)`. B → `Right`, the same way.
- Every edge is applied as it arrives, regardless of other controllers ("last signal wins"): if slot 1 holds X and slot 2 presses and releases X, the left button is released.
- The **owner** of a mouse button is the slot whose press last pressed it.

### Disconnect and disable

- On `Disconnected` or `SetEnabled(slot, false)`:
  - for every mouse button whose owner is that slot and which is still held → `ButtonUp`;
  - the slot loses cursor and scroll ownership;
  - its state is reset (next state after reconnect / enable is a baseline).
- A disabled slot's states are ignored completely.

### Last active slot

- A slot becomes the last active slot on: an X/B/Y/A press or release edge, or one of its sticks becoming active.
- `LastActiveSlotChanged` is raised only when the value changes.
- If the last active slot disconnects or is disabled, `LastActiveSlot` becomes `null` and the event is raised with `null`.

## App wiring

- `App` creates `InputMapper(Controllers, Mouse, () => Settings.Current, TimeProvider.System)`.
- All events are raised on the polling thread.

## Tests (TDD), with fake controller source, fake mouse and `FakeTimeProvider`

- cursor: full deflection at default sensitivity moves 10 px per 10 ms; Y inverted; first poll does not move; sensitivity 10 doubles the speed; half deflection uses the quadratic curve; fractional remainder is carried over; time step capped at 50 ms;
- dead zone: inside → no movement; outside → rescaled deflection; dead zone 0;
- scroll: up/down/left/right signs; default speed gives 12 units per 10 ms at full deflection; fractions carried over;
- settings change between polls applies on the next poll;
- buttons: X → left, B → right, press → down, release → up; baseline after connect produces no edges;
- two controllers: the most recently activated stick controls the cursor; the other takes over when it is released; same for scroll independently; button "last signal wins" scenario;
- disconnect / disable: releases owned held buttons; does not release buttons owned by another slot; disabled slot is ignored; re-enable starts with a baseline;
- last active slot: set on button edges and stick activation; event raised only on change; cleared on disconnect.

## Verification

| # | Check | How |
|---|---|---|
| 1 | Unit tests pass | `dotnet test` |
| 2 | Cursor, click, double click, drag-select, right click, scroll with a real controller | Manual: run the app |
| 3 | Two controllers, "last signal wins" | Manual: run the app with two controllers |
