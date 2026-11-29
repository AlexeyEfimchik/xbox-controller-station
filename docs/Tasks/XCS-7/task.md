# XCS-7: Input mapping engine

## Goal
Turn controller state into mouse actions according to the fixed layout.

## PRD references
FR-2.1–FR-2.4, FR-3.1–FR-3.4, FR-4.6, FR-5.1, FR-5.2, FR-6.3, FR-7.1–FR-7.3.

## Scope
- Mapping:
  - left stick → cursor movement; speed from the cursor sensitivity setting;
  - right stick → vertical and horizontal scrolling; speed from the scroll speed setting;
  - dead zone setting applies to both sticks;
  - X → left button, B → right button, mirrored directly: press = down, release = up.
- Only controllers that are enabled in the list produce actions (FR-4.6).
- Several controllers: "last signal wins" — when several controllers send input at the same time, the action that arrived last is applied and overrides the previous one. The exact definition of "signal" and "override" for sticks and buttons is fixed in the spec.
- Automatic release: if a controller disconnects or is disabled while it holds X or B, send the matching button up.
- Expose which controller sent the last signal (for the activity indicator, FR-6.3).
- Settings changes apply immediately, without a restart.
- Uses the interfaces from XCS-5 and XCS-6; reads settings from XCS-4.

## Out of scope
Global on/off and Y + A (XCS-8).

## Acceptance criteria
- Unit tests with fake controller and mouse services cover: stick to cursor/scroll mapping, dead zone, sensitivity and scroll speed, X/B down/up mirroring, "last signal wins" with two controllers, automatic release on disconnect and on disable, disabled controller ignored.
- Manual check: click, double click, drag-select and right click work with a real controller.

## Dependencies
XCS-4, XCS-5, XCS-6.
