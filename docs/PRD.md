# PRD: Xbox Controller Station

| Field | Value |
|---|---|
| Product | Xbox Controller Station |
| Document version | 0.2 (draft) |
| Date | 2026-11-29 |
| Status | Under review |
| Target release | v1.0 |

---

## 1. Overview

Xbox Controller Station is a Windows desktop application that lets a user control the mouse with an Xbox controller: move the cursor, click, double-click, drag and scroll. The application shows a list of connected Xbox controllers and lets the user enable or disable emulation for each one.

## 2. Problem

Windows has no built-in way to control the mouse cursor with an Xbox controller. A user who only has a controller at hand needs a way to operate the system without a physical mouse.

## 3. Goals and non-goals

### 3.1 Goals (v1)

- Emulate a mouse in Windows from an Xbox controller: cursor movement, left and right mouse buttons, scrolling.
- Support several controllers at the same time (up to 4).
- Show a list of connected controllers with basic information about each one.
- Let the user turn emulation on and off globally, directly from the controller.

### 3.2 Non-goals (v1)

- Any OS other than Windows.
- User-defined button remapping (the layout is fixed).
- Keyboard emulation.
- Actions for buttons not listed in section 5.2.
- More than 4 controllers.
- An installer (MSI/MSIX).
- Starting automatically with Windows.
- Quantitative performance targets (input latency, background CPU usage).

## 4. Users and scenarios

**Target user:** a Windows user who wants to operate the computer with an Xbox controller instead of a mouse.

| # | User story |
|---|---|
| US-1 | As a user, I want to move the cursor with the left stick so that I can operate the system without a mouse. |
| US-2 | As a user, I want to press X to left-click, and press X twice to double-click. |
| US-3 | As a user, I want to hold X and move the stick to select an area or drag an object. |
| US-4 | As a user, I want to press B to right-click (and press B twice to double right-click). |
| US-5 | As a user, I want to scroll content with the right stick. |
| US-6 | As a user, I want to press Y + A to quickly turn emulation off (for example, before starting a game) and press the same combination to turn it back on. |
| US-7 | As a user with several controllers, I want to see them in a list and enable or disable emulation for each one separately. |
| US-8 | As a user, I want to minimize the application to the system tray so that it keeps working in the background. |

## 5. Functional requirements

### 5.1 Controller detection

| ID | Requirement |
|---|---|
| FR-1.1 | The application detects all connected Xbox controllers, up to 4 at a time (the XInput limit). |
| FR-1.2 | Any connection type is supported as long as Windows recognizes the device as an Xbox controller: USB, Bluetooth, Xbox Wireless Adapter. |
| FR-1.3 | The controller list updates automatically when a controller is connected or disconnected, without restarting the application. |

### 5.2 Layout (fixed)

| ID | Controller input | Mouse action |
|---|---|---|
| FR-2.1 | Left stick | Move the cursor |
| FR-2.2 | Right stick | Scroll the mouse wheel (vertical and horizontal) |
| FR-2.3 | X button | Left mouse button |
| FR-2.4 | B button | Right mouse button |
| FR-2.5 | Y + A (pressed together) | Turn emulation on/off globally (see 5.4) |

All other inputs (LB, RB, LT, RT, D-pad, Start, View, stick clicks) are not used in v1.

### 5.3 Mouse button behavior

| ID | Requirement |
|---|---|
| FR-3.1 | Buttons are mirrored directly: pressing X sends "left button down" to the system, releasing X sends "left button up". B works the same way with the right button. |
| FR-3.2 | The application does not detect single clicks, double clicks or holds itself. Windows recognizes them using its own double-click settings. The application adds no delays. |
| FR-3.3 | While X is held, the left mouse button stays down. Moving the cursor with the left stick during that time acts as a drag. |
| FR-3.4 | If a controller disconnects, or emulation is turned off (globally or for that controller), while X or B is held, the application automatically sends the matching "button up" so that the mouse button does not get stuck. |

### 5.4 Turning emulation on and off

| ID | Requirement |
|---|---|
| FR-4.1 | Pressing Y + A on any controller that is enabled in the list toggles emulation globally, for all controllers at once. |
| FR-4.2 | A controller that is disabled in the list is ignored completely, including Y + A. |
| FR-4.3 | While emulation is turned off globally, controller input is not converted into mouse actions. Only Y + A is processed, so that emulation can be turned back on. |
| FR-4.4 | When emulation is toggled with Y + A, the controller on which the combination was pressed vibrates briefly. |
| FR-4.5 | When emulation is toggled with Y + A, a Windows notification shows the new state ("Emulation on" or "Emulation off"). |
| FR-4.6 | The main window has an on/off switch for each controller. A disabled controller does not control the mouse. |
| FR-4.7 | When the application starts, emulation is always on globally and every controller is enabled in the list. |

### 5.5 Several controllers at once

| ID | Requirement |
|---|---|
| FR-5.1 | All enabled controllers control the same system mouse. |
| FR-5.2 | Conflicts are resolved by the "last signal wins" rule: when several controllers send input at the same time (button presses or stick movement), the action that arrived last is applied and overrides the previous one. |

### 5.6 Main window

For each connected controller the list shows:

| ID | Requirement |
|---|---|
| FR-6.1 | Slot number, 1 to 4. |
| FR-6.2 | Battery level (for wireless controllers). |
| FR-6.3 | Activity indicator: highlights the controller that sent the last signal. |
| FR-6.4 | On/off switch for emulation on that controller (see FR-4.6). |

In addition:

| ID | Requirement |
|---|---|
| FR-6.5 | The main window shows the current global emulation state (on or off). |

### 5.7 Settings

| ID | Requirement |
|---|---|
| FR-7.1 | The user can set the cursor sensitivity (speed). |
| FR-7.2 | The user can set the stick dead zone. |
| FR-7.3 | The user can set the scroll speed for the right stick. |
| FR-7.4 | The user can choose the interface language: English or Russian. |
| FR-7.5 | Cursor sensitivity, dead zone, scroll speed and interface language are saved between application runs. Nothing else is saved (per-controller switches and the global emulation state are reset at startup, see FR-4.7). |

### 5.8 Window lifecycle and system tray

| ID | Requirement |
|---|---|
| FR-8.1 | The application starts as a regular windowed application. |
| FR-8.2 | Clicking the window's close button (X) shows a dialog with two choices: "Minimize" or "Exit". |
| FR-8.3 | "Minimize" hides the window. The application keeps running in the background and shows an icon in the system tray. Emulation keeps working. |
| FR-8.4 | "Exit" closes the application completely. |
| FR-8.5 | Double-clicking the tray icon opens the main window. |
| FR-8.6 | Right-clicking the tray icon opens a context menu with a single item, "Exit", which closes the application completely. |
| FR-8.7 | The tray icon shows the global emulation state: a different icon for on and off. |

## 6. Non-functional requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-1 | Platform | Windows 10 and Windows 11, x64. |
| NFR-2 | Stack | .NET 10 (LTS), WPF. |
| NFR-3 | Distribution | Portable: a single self-contained executable, no installation. |
| NFR-4 | Localization | All interface text lives in separate resource files, one per language (EN, RU). No text is hard-coded in code or XAML. The language is switched in Settings. |
| NFR-5 | Responsiveness | Button presses reach the system without artificial delays (see FR-3.2). |
| NFR-6 | Privileges | The application runs as administrator and requests elevation (UAC) at every start, so that it can send input to elevated windows such as Task Manager. |

## 7. Technical notes

- **Input API:** XInput (limit of 4 controllers). It also provides battery level and vibration control.
- **Mouse emulation:** Win32 `SendInput`.
- **Elevation:** the application manifest requests administrator rights (`requireAdministrator`). Without it, Windows (UIPI) blocks input to windows that run with higher privileges.
- **Known limitation:** even with administrator rights, Windows does not accept emulated input on the secure desktop (UAC prompts, the lock screen, Ctrl+Alt+Del screen).

## 8. Acceptance criteria (v1)

1. When 1 to 4 Xbox controllers are connected (USB, Bluetooth or adapter), all of them appear in the list with their slot number. Wireless controllers show their battery level.
2. The left stick of any enabled controller moves the cursor. The right stick scrolls.
3. A single press of X is a left click, a double press is a double click, holding X while moving the stick selects or drags. B does the same with the right button.
4. Disconnecting a controller or turning emulation off while X or B is held releases the mouse button.
5. Y + A on any enabled controller turns emulation off for all controllers. The controller vibrates and a Windows notification appears. Pressing Y + A again turns emulation back on.
6. Y + A on a controller that is disabled in the list does nothing.
7. A controller disabled in the list does not control the mouse. The other controllers keep working.
8. When two controllers send input at the same time, the last one wins.
9. The activity indicator in the list highlights the controller that sent the last signal.
10. The global emulation state is shown in the main window and by the tray icon.
11. After a restart, cursor sensitivity, dead zone, scroll speed and language are restored. Emulation is on and all controllers are enabled.
12. The interface language switches between EN and RU in Settings. All text comes from resource files.
13. Closing the window shows the "Minimize / Exit" choice. Minimize sends the application to the tray and emulation keeps working. Double-clicking the tray icon opens the window. Right-clicking it shows only "Exit".
14. The application requests administrator rights at start and can control elevated windows (for example, Task Manager).
15. The application runs from a single .exe on clean Windows 10 x64 and Windows 11 x64 without .NET preinstalled.

## 9. Open questions

None at this time.
