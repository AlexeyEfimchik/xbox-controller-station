# XCS-5: Controller detection and state polling

## Goal
Detect connected Xbox controllers and read their state through XInput.

## PRD references
FR-1.1, FR-1.2, FR-1.3, FR-6.1, FR-6.2, section 7.

## Scope
- Controller service on top of XInput:
  - polls slots 1–4;
  - raises events when a controller connects or disconnects;
  - provides the current state of each connected controller: buttons (X, B, Y, A), left stick, right stick;
  - provides the battery level for wireless controllers;
  - can trigger a short vibration on a given controller (used by XCS-8).
- Works for every connection type that Windows exposes through XInput: USB, Bluetooth, Xbox Wireless Adapter.
- The service is behind an interface so the mapping logic (XCS-7) can be tested with a fake controller source.
- Polling interval and threading model are defined in the spec.

## Out of scope
Converting input to mouse actions (XCS-7), UI (XCS-9).

## Acceptance criteria
- Connecting and disconnecting a controller is reported without restarting the app.
- Up to 4 controllers are detected at the same time, each with its slot number.
- Battery level is reported for wireless controllers.
- Vibration can be triggered on a chosen controller.

## Dependencies
XCS-2.
