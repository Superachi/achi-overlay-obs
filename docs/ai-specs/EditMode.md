# Spec: Edit Mode

Status: iteration 1 built, not yet checked.

Arrange the widgets with the mouse. Builds on [Widget.md](Widget.md) and [TopBar.md](TopBar.md).

```
[Edit mode] ──on──> click widget ──> bounding box ──> move / scale ──> layout.cfg
                    right-click widget ──> dropdown of options
```

## Bounding box

A widget's clickable area, which is its `Position`, `Size` and `Scale`.

| Widget | Box                                             |
|--------|-------------------------------------------------|
| Image  | The image or GIF frame                          |
| Chat   | Its `width` x `height`, also where it is empty  |

```
┌───────────────────┐
│                   │   drag inside  = move
│      widget       │
│                   │
└───────────────────■   drag handle  = scale
```

## Pieces

| Piece          | Built on (Godot)  | Job                                       |
|----------------|-------------------|-------------------------------------------|
| `EditMode`     | `Node`            | On or off, mouse input, selected widget   |
| `SelectionBox` | `Control`         | Draws the box and handle over the widget  |
| Right-click    | `PopupList` (ours) | The same list the dropdowns use          |

- Code goes in `frontend/edit/`.
- Widgets don't handle the mouse themselves; `EditMode` does it for all of them.
- Colours come from `theme.tres`.

## Behaviour

| Case                             | Result                                       |
|----------------------------------|----------------------------------------------|
| Start of the game                | Edit mode off                                |
| Edit mode off                    | Clicking widgets does nothing                |
| Click a widget                   | It is selected and its box shows             |
| Widgets overlap                  | The one drawn on top is selected             |
| Click empty space                | Nothing selected                             |
| Switch edit mode off             | Box and menu disappear                       |
| Scale                            | Same on both axes; top-left corner stays put |
| Smallest scale                   | Shortest side stays at least 20 px           |
| Mouse released after a change    | Widget saved to `layout.cfg`                 |
| Click without moving             | Nothing saved                                |
| Top bar, menu or modal in use    | Clicks don't reach widgets                   |
| Image dropped during edit mode   | Added as usual, and selectable               |

OBS captures the window, so the box and menus show on stream.

## Iterations

| # | Build                                              | Check                                             |
|---|----------------------------------------------------|---------------------------------------------------|
| 1 | Top bar button toggles edit mode; stays highlighted while on | Highlight follows each click; both changes are logged |
| 2 | Click selects a widget and shows its box           | Right widget is picked, also when overlapping     |
| 3 | Drag inside the box to move                        | Widget and box follow the mouse                   |
| 4 | Corner handle to scale                             | Grows and shrinks in proportion                   |
| 5 | Save position and scale on mouse release           | Both survive a restart                            |
| 6 | Right-click opens a dropdown at the mouse          | Opens on a widget only; closes on a click elsewhere |
| 7 | Options in that dropdown                           | Each one acts and survives a restart              |

## Open questions

| Question                           | Suggestion                                   | Iteration |
|------------------------------------|----------------------------------------------|-----------|
| Which right-click options?         | Bring to front, send to back, delete (images, with a confirmation) | 7 |
| Does Escape leave edit mode?       | No, the button only                          | 1         |
| Keep widgets on the screen?        | Yes, at least 20 px stays visible            | 3         |

## Not included

- Resizing the chat box (`width`, `height`)
- Handles on the other corners, rotating
- Undo
- Selecting several widgets
