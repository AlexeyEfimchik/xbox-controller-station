# ADR-002: Controller polling thread and timer resolution

- Status: Accepted
- Date: 2026-11-29
- Task: XCS-5

## Context

XInput has no events; controllers must be polled. The agreed polling interval is ~8 ms (125 Hz). The default Windows timer resolution is ~15.6 ms, so `Thread.Sleep(8)`, `System.Threading.Timer` and `PeriodicTimer` actually wake up every ~15.6 ms.

## Options

1. `DispatcherTimer` on the UI thread — tied to UI load, same 15.6 ms resolution.
2. Thread-pool timer (`PeriodicTimer`) — same 15.6 ms resolution.
3. Dedicated background thread + `timeBeginPeriod(1)` while polling runs, with `Thread.Sleep` until the next scheduled tick (`Stopwatch`-based schedule).

## Decision

Option 3. A dedicated background thread polls all controllers. While it runs, the process requests 1 ms timer resolution with `timeBeginPeriod(1)` and releases it with `timeEndPeriod(1)` when polling stops.

## Consequences

- Polling runs at ~8 ms regardless of UI load.
- Controller events are raised on the polling thread. UI consumers must marshal to the dispatcher.
- Slightly higher power use while the app runs, as with any app that raises the timer resolution.
