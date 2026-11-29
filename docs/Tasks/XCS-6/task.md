# XCS-6: Mouse output service

## Goal
Send mouse input to Windows.

## PRD references
FR-2.1–FR-2.4, FR-3.1, FR-3.2, section 7.

## Scope
- Mouse service on top of Win32 `SendInput`:
  - relative cursor movement;
  - left button down / up;
  - right button down / up;
  - vertical and horizontal wheel scrolling.
- The service sends exactly what it is asked: no click or double-click detection, no added delays (FR-3.2).
- The service tracks which mouse buttons it currently holds down, so XCS-7 can release them (FR-3.4).
- The service is behind an interface so the mapping logic (XCS-7) can be tested with a fake.

## Out of scope
Deciding when to send input (XCS-7).

## Acceptance criteria
- Each operation produces the matching effect in Windows (manual check).
- Down followed by up within the system double-click time, twice, is recognized by Windows as a double click.
- With administrator rights, input reaches elevated windows such as Task Manager.

## Dependencies
XCS-2.
