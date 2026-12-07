# Dragging and nudging

How to place widgets exactly in edit mode. Spec: issue #44. Older notes: [EditMode.md](ai-specs/EditMode.md).

## Keys

| Input | Does |
|---|---|
| Drag | Moves the widget, whole pixels, at least 20 px stays on screen |
| `Shift` + drag | Keeps it on a horizontal or vertical line: the way the mouse moved further from where the drag began. Follows the mouse, so moving back past the start switches |
| `Ctrl` + drag | Snaps the top-left corner (the widget's `Position`) to a 32 px grid from the screen's top-left |
| `Shift` + `Ctrl` + drag | The line first, then the grid along that line only (the other axis keeps its value) |
| Arrow keys | Nudge the selection 1 px. Hold to repeat |
| `Shift` + nudge key | 10 px steps |
| `Ctrl` + `Z` / `Y` | Undo / redo (so `Ctrl` never nudges) |
| Right-click > `Position` | `Center on screen`, `Center horizontally`, `Center vertically`, and `Align to edge` (a side or corner: the widget's box touches the screen's edge) |

- A drag, and a held nudge key, are each one undo step.
- Keys are read when the mouse moves, so pressing `Shift` or `Ctrl` mid-drag applies from the next move.
- The screen limit wins over the grid, so a widget at the edge may be off the grid.
- Nudging is ignored when edit mode is off, nothing is selected, a drag or modal is active, or a text box has focus.

## Locked widgets

Spec: issue #51. Lock with a row's lock button in the widget list, or right-click > `Lock` / `Unlock`.

| On a locked widget | Happens |
|---|---|
| Click, right-click or image drop on the overlay | Goes through, to the unlocked widget below or empty space, unless it is selected |
| Right-click or image drop while selected | Reaches it (its menu, a new picture), where no unlocked widget is under the mouse |
| Click its row | Selects it: drag, nudge, scale and properties work as usual |
| Drag while selected | Moves it, where no unlocked widget is under the mouse |
| `Duplicate` | The copy is unlocked |

- An empty Image's drop zone doesn't light up while it is locked and not selected.
- Only edit mode: a locked sound button still plays.
- Saved with the layout and its slots, and undoable.

## Where in the code

| Part | File |
|---|---|
| Line lock and grid snap (static, reusable) | `frontend/edit/drag/DragConstraints.cs` |
| Grid size constant | `MoveDrag.GridSize` |
| Key to direction, step sizes | `frontend/edit/NudgeKeys.cs` |
| Nudge hold as one history step | `frontend/edit/Nudger.cs` |
| Repeating (any modifier, or none) | `frontend/edit/KeyRepeat.cs` |
| Centering on one axis | `OverlayWidget.CenteredHorizontally/Vertically`, `WidgetActions` |
| What a click picks, so what locking blocks | `EditMode.Under` |
