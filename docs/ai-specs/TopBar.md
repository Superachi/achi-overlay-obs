# Spec: Top Bar, Buttons and Dropdowns

Status: all 4 iterations done.

A bar that shows when the mouse is at the top of the screen, like the menu bar in a drawing app or Notepad++. Edit mode comes later and is switched on from here.

```
┌──────────────────────────────────────────┐
│ [View ▾] [Help ▾]  [Edit mode]           │  top bar
├─┬──────────────┬─────────────────────────┘
  │ Item         │
  │ Submenu    ▸ ├──────────────┐
  └──────────────┤ Item         │
                 │ Submenu    ▸ │ ... any depth
                 └──────────────┘
```

(Menu names are examples.)

## Pieces

```
ActionButton (Button)         text + action
Dropdown (MenuButton)         opens a PopupMenu built from MenuEntry
  └─ entry with children      becomes a PopupMenu submenu
TopBar                        a row of ActionButtons and Dropdowns
```

| Piece          | Built on (Godot)                 | Job                                    |
|----------------|----------------------------------|----------------------------------------|
| `ActionButton` | `Button`                         | Runs the `Action` plugged into it      |
| `MenuEntry`    | C# record                        | Label, plus an action or child entries |
| `Dropdown`     | `MenuButton`, `PopupMenu`        | Turns entries into menu items          |
| `TopBar`       | `CanvasLayer`, `PanelContainer`, `HBoxContainer` | Holds items, shows and hides |

```csharp
var button = new ActionButton("Say hello", () => Log.Info("hello"));
public record MenuEntry(string Label, Action OnPressed = null, MenuEntry[] Children = null);
```

Buttons and menu entries are both given an `Action`. Menu items are not `ActionButton`s.

Code in `frontend/ui/`, grouped as in [UiFolders.md](UiFolders.md).

## Behaviour

| Case                          | Result                    |
|-------------------------------|---------------------------|
| Mouse within 40 px of the top | Bar shows                 |
| Mouse moves below the bar     | Bar hides                 |
| A dropdown is open            | Bar stays                 |
| Mouse leaves the window       | Bar hides, unless a dropdown is open |
| Start of the game             | Bar hidden                |

OBS captures the window, so the bar and its menus are visible on stream while open.

## Iterations

| # | Build                                  | Check                                  |
|---|----------------------------------------|----------------------------------------|
| 1 | `ActionButton` with a log action       | Clicking it logs a line                |
| 2 | `Dropdown` with `PopupMenu`, one level | Opens; each entry runs its action      |
| 3 | Submenus from child entries            | Submenus open at any depth             |
| 4 | `TopBar` with show and hide            | Appears at the top with the items in it |

Until iteration 4, a test button or dropdown is placed directly on the screen and removed afterwards.

## Not included

- Edit mode itself (its button only logs for now)
- Keyboard shortcuts, icons, custom styling

## Addition: window buttons

Status: done.

```
┌──────────────────────────────────────────┐
│ [View ▾] [Edit mode]             [_] [X] │
└──────────────────────────────────────────┘
```

| Button | Action (built into Godot)                      |
|--------|------------------------------------------------|
| `_`    | `GetWindow().Mode = Window.ModeEnum.Minimized` |
| `X`    | `GetTree().Quit()`                             |

| Topic     | Choice                                                    |
|-----------|-----------------------------------------------------------|
| Buttons   | `ActionButton`; icons come with [Styling.md](Styling.md) |
| Placement | `TopBar` takes left and right items, with an expanding spacer between |
| Confirm   | None: `X` closes at once                                  |

| # | Build                    | Check                                                |
|---|--------------------------|------------------------------------------------------|
| 5 | `_` and `X` on the right | `X` closes; `_` minimises and restoring is fullscreen again |

OBS may show a frozen or empty picture while the window is minimised.

## Addition: send to back

Status: done.

A `↓` button, left of `_`, puts the overlay behind all other windows without minimising it, so OBS keeps getting a live picture.

```
button ──> DisplayServer.WindowGetNativeHandle ──> Windows SetWindowPos(HWND_BOTTOM)
```

| Topic     | Choice                                                         |
|-----------|----------------------------------------------------------------|
| API       | Godot has no "send to back", so we call `user32.dll` ourselves |
| Packages  | None                                                           |
| Focus     | Given to the desktop, so one taskbar click returns the overlay |
| Platform  | Windows only; elsewhere the button is left out                 |
| Code      | `frontend/ui/topbar/WindowOrder.cs`, the only place with the OS call  |
| Return    | Click the overlay in the taskbar, or Alt+Tab                   |

| # | Build        | Check                                                          |
|---|--------------|----------------------------------------------------------------|
| 6 | `↓` button   | Window goes behind others; OBS stays live; one taskbar click brings it back |
