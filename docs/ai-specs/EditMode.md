# Spec: Edit Mode

Status: iterations 1 to 11b done.

Arrange the widgets with the mouse. Builds on [Widget.md](Widget.md) and [TopBar.md](TopBar.md).

```
[Edit mode] ──on──> click widget ──> bounding box ──> move / scale ──> layout.cfg
                    right-click widget ──> dropdown of options
Ctrl+Z / Ctrl+Y ──> undo / redo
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
| `EditMode`     | `CanvasLayer`     | On or off, mouse input, selected widget   |
| `UndoRedo`     | Built into Godot  | Keeps the edit history                    |
| `SelectionBox` | `Control`         | Draws the box and handle over the widget  |
| Right-click    | `PopupList` (ours) | The same list the dropdowns use          |

- Code goes in `frontend/edit/`.
- Widgets don't handle the mouse themselves; `EditMode` does it for all of them.
- Colours come from `theme.tres`.

## Edit history

Every change is recorded as an action that knows how to replay and how to revert itself.
Built on Godot's `UndoRedo` class, which does exactly this.

```
change ──> UndoRedo action: do = new value, undo = old value ──> apply ──> save
Ctrl+Z ──> undo ──> save
Ctrl+Y ──> redo ──> save
```

| Action        | Do                      | Undo                         |
|---------------|-------------------------|------------------------------|
| Move          | New `position`          | Old `position`               |
| Scale         | New `scale`             | Old `scale`                  |
| Layer change  | New `z_index`           | Old `z_index`                |
| Delete widget | Soft delete: hide it and mark it | Show it, remove the mark |
| Drop images   | Show them (added the first time) | Soft delete them          |

| Case                           | Result                                           |
|--------------------------------|--------------------------------------------------|
| One drag, from press to release | One action                                      |
| Nothing changed                | Nothing recorded                                 |
| New change after an undo       | The undone actions are dropped                   |
| Nothing left to undo or redo   | Nothing happens                                  |
| Undo or redo                   | Logged with the action's name, e.g. `undo: Move image_4` |
| Edit mode off                  | `Ctrl+Z` and `Ctrl+Y` do nothing                 |
| Edit mode off and on again     | History is kept                                  |
| Undo while dragging, or with a modal open | Ignored                               |
| Restart                        | History is empty                                 |
| Deleted widget                 | Gone from the screen, kept until the game closes |

### Holding the keys

```
press ──> 1 step ── wait 0.4 s ──> step ─ 0.08 s ─> step ─ 0.08 s ─> ... until released
```

| Case                                   | Result                                      |
|----------------------------------------|---------------------------------------------|
| Short press                            | One step, as now                            |
| `Ctrl`, `Z` or `Y` released            | Repeating stops                             |
| Other key of the pair pressed          | Switches to that one, with a new first wait |
| Drag, modal, edit mode off, focus lost | Repeating stops                             |
| Nothing left                           | Nothing happens                             |

- Our own timing, in a small `KeyRepeat` class, rather than the keyboard's repeat,
  so it is the same on every PC and can be tuned.
- Both times are constants in that class.

### Deleting: soft, then hard

```
delete ──> soft: hidden, deleted=true in layout.cfg ──(undo)──> back
                        │
        session start or end
                        v
           hard: section removed, image file removed
```

| Case                                    | Result                                          |
|-----------------------------------------|-------------------------------------------------|
| Which widgets                           | Any                                             |
| Soft-deleted widget                     | Not drawn, can't be selected                    |
| Start and end of every game session     | Everything marked is hard-deleted               |
| Image file used by another widget       | File kept                                       |
| Original file that was dropped in       | Never touched; we only remove our copy          |

### Dropping images

| Case                              | Result                                                   |
|-----------------------------------|----------------------------------------------------------|
| Edit mode off                     | Nothing is added; a log warning says why                 |
| Several files at once             | One action: a single `Ctrl+Z` removes them all           |
| Same file dropped again           | A new widget and file copy; a soft-deleted one stays so  |
| Undone, then another change made  | Stays soft-deleted, and the cleanup removes it           |

**Rule for later features:** anything that changes a widget goes through the history, never directly.

## Right-click menu

```
Delete
Duplicate
Transform ›   Reset scale
              Center on screen
              Flip horizontally
              Flip vertically
Ordering  ›   Send to back
              Send to front
```

| Option            | Does                                                      |
|-------------------|-----------------------------------------------------------|
| Delete            | Soft delete, see Edit history                             |
| Duplicate         | Same widget and settings, new id, 30 px down and right, kept on screen, on top, selected |
| Reset scale       | Scale 1.0; top-left stays, unless that leaves it off screen |
| Center on screen  | Middle of the widget to the middle of the screen          |
| Flip              | See Flipping text; saved as `flip_h`, `flip_v`            |
| Send to back      | Layer one below the lowest other widget                   |
| Send to front     | Layer one above the highest other widget                  |

Every option is one action in the history, and is saved.

### Staying on screen

One shared method on `OverlayWidget` gives the nearest allowed position, with at least
20 px on screen. Dragging, `Center on screen`, `Duplicate` and any later repositioning
use it, so none has its own check.

```csharp
// Returns it, so history can record it. Give the scale if that is changing too.
public Vector2 KeepOnScreen(Vector2 position, float? scale = null);
```

### Flipping text

| Widget    | `Flip horizontally`                  | `Flip vertically` |
|-----------|--------------------------------------|-------------------|
| Image     | Mirrors the picture                  | Mirrors it        |
| Chat, log | Text aligns right instead of left; never mirrored | Not offered |

### Per widget kind

```csharp
// OverlayWidget: the default list
public virtual MenuEntry[] Menu(WidgetActions actions) => actions.Defaults(this);

// A subclass adds to it ...
public override MenuEntry[] Menu(WidgetActions actions) => [.. base.Menu(actions), extra];
// ... or replaces it
public override MenuEntry[] Menu(WidgetActions actions) => [ownEntry];
```

`WidgetActions` (in `frontend/edit/`) holds what the options do, so every change goes
through the history and a replaced list can still reuse single entries.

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
| Handle under another widget      | The handle still wins                        |
| Move near a screen edge          | At least 20 px stays on the screen           |
| Mouse released after a change    | Widget saved to `layout.cfg`                 |
| Click without moving             | Nothing saved                                |
| Right-click a widget             | It is selected and its menu opens at the mouse |
| Click outside that menu          | Closes it, and does nothing else             |
| Top bar, menu or modal in use    | Clicks don't reach widgets                   |
| Image dropped during edit mode   | Added, selectable and undoable               |

OBS captures the window, so the box and menus show on stream.

## Iterations

| # | Build                                              | Check                                             |
|---|----------------------------------------------------|---------------------------------------------------|
| 1 | Top bar button toggles edit mode; stays highlighted while on | Highlight follows each click; both changes are logged |
| 2 | Click selects a widget and shows its box           | Right widget is picked, also when overlapping     |
| 3 | Drag inside the box to move                        | Widget and box follow the mouse                   |
| 4 | History for moves, with `Ctrl+Z` and `Ctrl+Y`      | Several moves undo and redo in order              |
| 5 | Corner handle to scale, recorded in history        | Grows and shrinks in proportion; can be undone    |
| 5b | Hold `Ctrl+Z` or `Ctrl+Y` to repeat              | One step, a pause, then a quick run until released |
| 6 | Save after each change, undo and redo              | What is on screen survives a restart              |
| 7 | Right-click opens a dropdown at the mouse          | Opens on a widget only; closes on a click elsewhere |
| 8 | Default list from the widget, with `Ordering`      | Both act, can be undone and survive a restart     |
| 9 | `Transform`: reset scale and center; `KeepOnScreen`, also used by dragging | Same |
| 10 | `Transform`: both flips                           | Images and GIFs mirror; chat and log text aligns right |
| 11 | Delete as a soft delete                           | Widget goes; `Ctrl+Z` brings it back              |
| 11b | Drops: only in edit mode, as one undoable action  | Refused when off; one `Ctrl+Z` removes a whole batch |
| 12 | Hard delete at session start and end              | Section and image file are gone after a restart   |
| 13 | Duplicate                                         | Copy appears; can be undone; survives a restart   |

## Open questions

| Question                           | Suggestion                                   | Iteration |
|------------------------------------|----------------------------------------------|-----------|
| Duplicate chat and log too?        | Yes; a copied chat shows new messages        | 13        |
| Confirm before deleting?           | No, undo covers it                           | 11        |
| How to get a deleted chat or log back after closing? | Add it again from the `View` menu, built later | 12 |

## Not included

- Resizing the chat box (`width`, `height`)
- Handles on the other corners, rotating
- Keeping the history after a restart
- Undo and redo buttons: hotkeys only for now, UI can come later
- Selecting several widgets
- A pop-up telling why a drop was refused; planned for later
