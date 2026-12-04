# Spec: Modal Pop-up

Status: all 5 iterations done.

A box in the middle of the screen that must be dealt with first. The rest of the screen darkens and stops reacting.

```
░░░░░░░░░░░░░░░ darkened screen ░░░░░░░░░░░░░░░
░░░░░░░┌──────────────────────────────┐░░░░░░░░
░░░░░░░│ Title                    [X] │░░░░░░░░  top bar
░░░░░░░├──────────────────────────────┤░░░░░░░░
░░░░░░░│ Message text, wrapping over  │░░░░░░░░  message
░░░░░░░│ several lines if needed.     │░░░░░░░░
░░░░░░░│                              │░░░░░░░░
░░░░░░░│       [Options ▾] [OK]       │░░░░░░░░  buttons, dropdowns
░░░░░░░└──────────────────────────────┘░░░░░░░░
```

## Use

```csharp
Modal modal = null;
modal = new Modal("Close the overlay", "Are you sure?",
    new ActionButton(new MenuEntry("Cancel", () => modal.Close())),
    new ActionButton(new MenuEntry("Close", Quit)));
host.AddChild(modal);
```

| Part     | Built from                                                    |
|----------|---------------------------------------------------------------|
| `Modal`  | `CanvasLayer` above the top bar, below tooltips               |
| Darken   | Full-screen `ColorRect` that catches all clicks               |
| Box      | `PanelContainer`, 480 px wide, height fits the content        |
| Top bar  | Title and an `ActionButton` with the `xmark` icon             |
| Bottom   | Any `ActionButton` or `Dropdown`, centred               |
| Looks    | `theme.tres`                                                  |
| Code     | `frontend/ui/controls/Modal.cs`                               |

## Behaviour

| Case                          | Result                                          |
|-------------------------------|-------------------------------------------------|
| Opens                         | Darkening fades in; box slides down from 60 px above while fading in |
| Closes                        | Slides back up while fading out, then removes itself                  |
| `X` or Escape                 | Closes                                          |
| Click on the darkened screen  | Nothing                                         |
| A button in the bottom row    | Runs its action; the action decides about closing |
| Top bar                       | Hides and does not come back while open         |
| Open menus                    | Close                                           |
| Image dropped on the window   | Ignored                                         |
| Chat and GIFs                 | Keep running, darkened                          |
| A second modal while one is open | Not opened                                   |

OBS captures the window, so the modal and the darkening show on stream.

## Iterations

| # | Build                                        | Check                                |
|---|----------------------------------------------|--------------------------------------|
| 1 | Darkening and box with title, message, `X`; opened from `View` | Centred; blocks clicks; `X` and Escape close |
| 2 | Bottom row                                   | Buttons act; a dropdown opens properly |
| 3 | Disable the top bar and image drops          | Neither reacts while open            |
| 4 | Animation                                    | Slides and fades both ways           |
| 5 | Confirm before closing and minimizing        | Both buttons ask first; Cancel does nothing |

## Not included

- Dragging or resizing the modal
- Text input fields

## Confirmations

`Modal.Confirm(title, message, confirmLabel, onConfirm)` gives Cancel plus a button that goes ahead.

| Button | Warns that                                          |
|--------|-----------------------------------------------------|
| `X`    | The overlay disappears from the stream              |
| `_`    | OBS may show a frozen or empty picture              |

Closing the window another way (Alt+F4, `stop-game.ps1`) does not ask.
