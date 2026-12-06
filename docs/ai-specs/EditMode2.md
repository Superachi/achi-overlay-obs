# Spec: Edit Mode, Part 2

Status: all iterations done.

Adding widgets and typing exact values. Builds on [EditMode.md](EditMode.md).

## Menus

```
┌────────────────────────────────────────────────────┐
│ [View ▾] [Edit mode] [Add widget ▾]    [↻][↓][_][X]│  stays while edit mode is on
└──────────────────────┬─────────────┐───────────────┘
                       │ Chat        │
                       │ Log         │
                       │ Image       │  explains drag and drop
                       │ Game space  │
                       └─────────────┘
```

| Case                    | Result                                                          |
|-------------------------|-----------------------------------------------------------------|
| Edit mode on            | Top bar stays; `Add widget` shows                               |
| Edit mode off           | Top bar hides as before; `Add widget` is gone                   |
| Modal open              | Top bar hides, as now                                           |
| Add chat, log or space  | New widget in the screen centre, on top, selected; one undoable action |
| Add `Image`             | Modal: drag PNG, JPG or GIF files onto the overlay. Button: `OK` |
| Widget under the bar    | Can't be clicked there; drag it by a part below the bar         |
| Right-click empty space | Same list at the mouse; see [#36](https://github.com/Superachi/achi-overlay-obs/issues/36) |

**Screen centre:** one method on `OverlayWidget` returns the centred, whole-pixel position.
Adding and `Center on screen` both use it.

```csharp
public Vector2 CenteredPosition(); // returns it, so history can record it
```

## Input fields

Built on Godot's own controls, styled in `theme.tres`. Code in `frontend/ui/controls/`.

| Element       | Built on                   | Given                                         |
|---------------|----------------------------|-----------------------------------------------|
| `NumberField` | `SpinBox`                  | Label, value, min, max, step, action          |
| its slider    | `HSlider`, optional        | Shares the field's range (`Range.Share`)      |
| `TextField`   | `LineEdit`                 | Label, value, action                          |

| Case                         | Result                                      |
|------------------------------|---------------------------------------------|
| `Enter` or clicking away     | Value applied                               |
| `Escape`                     | Old value back                              |
| Number outside min and max   | Clamped                                     |
| Not a number                 | Old value back                              |
| Dragging the slider          | Live preview; one action on release         |
| Typing in a field            | `Ctrl+Z` undoes text, not the edit history  |

## Widgets

### Properties panel

Right-click > `Properties` opens a small panel next to the widget, so changes are visible live.

```
┌ chat ───────────────── [X] ┐
│ Scale   [ 1.00 ]  ──●───── │
│ Width   [  395 ]           │
│ Height  [  310 ]           │
└────────────────────────────┘
```

| Setting | Widgets          | Min  | Max  | Slider |
|---------|------------------|------|------|--------|
| Scale   | All              | 0.2  | 10   | Yes    |
| Width   | Chat, log, space | 50   | 1920 | No     |
| Height  | Chat, log, space | 50   | 1080 | No     |

Chat also has a text row, `Channel`: see below.

- Each widget kind supplies its rows, as it does its menu.
- Every change goes through the edit history and is saved.
- It sits right of the widget, else left of it, else at the mouse, and never under the top bar.
- The right-click menu keeps clear of the top bar too.
- It can be dragged by its title; where it was left is not remembered.
- The panel closes on `X`, when its widget is no longer selected, and when edit mode goes off.
- The scale limits also apply to the drag handle.
- The slider is finer at the low end (`ExpEdit`) and ignores the keys.
- The wheel over it changes the value by one step, 0.01 for scale; notches less than 0.8 s apart are one undo step.
- Undo and redo update the shown values.
- It fades and grows in and out, as the menus do.
- A number with a default has a reset button left of its name; scale resets to 1.
- Boxes and sliders line up across rows.
- Width and height change the box, not the text size: chat text rewraps.

### Channel

| Topic    | Choice                                                                   |
|----------|--------------------------------------------------------------------------|
| Scope    | One for the whole overlay: every chat widget shows and changes the same  |
| Saved in | `user://config.cfg`, `[twitch] channel`                                  |
| Input    | `#` and capitals are accepted and removed; empty means no channel        |
| Invalid  | Not letters, digits or `_`, or over 25: old value back, with a warning   |
| Applying | Switches at once, without restart; messages already shown stay           |
| History  | One undo step; undo switches back                                        |

### Game space

A see-through black box marking where the OBS game capture goes.

| Topic    | Choice                                              |
|----------|-----------------------------------------------------|
| Type     | `space`, class `SpaceWidget`                        |
| Colour   | Black at 30 %, in `theme.tres`                      |
| Default  | 1465 x 830, from [Overlay.md](Overlay.md)           |
| Behaves  | Like any widget: move, scale, order, delete, copy   |
| Flips    | None                                                |
| On stream | Visible wherever OBS sources don't cover it        |

#### Stripes and label

```
╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱
╱╱╱╱   Reserved space   ╱╱╱╱
╱╱╱╱     1465 x 830     ╱╱╱╱
╱╱╱╱  1.77:1 (≈ 16:9)   ╱╱╱╱
╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱╱
```

| Topic   | Choice                                                                 |
|---------|------------------------------------------------------------------------|
| Stripes | Diagonal, faint, over the black; same thickness at any scale           |
| Size    | Pixels on screen (size times scale), which is what OBS needs           |
| Ratio   | `16:9` when exact; otherwise `1.77:1`, plus `≈ 16:9` if within 2 %     |
| Common  | 16:9, 16:10, 4:3, 21:9                                                 |
| Text    | Centred, not stretched by the widget's scale; updates while resizing   |

### Edge handles

The selected chat, log or game space also has a handle in the middle of each edge.
A box widget kind can turn this off by overriding `CanResize`; the fields stay.

| Case                    | Result                                           |
|-------------------------|--------------------------------------------------|
| Drag left or right      | Width changes; the opposite edge stays put       |
| Drag top or bottom      | Height changes; the opposite edge stays put      |
| Limits                  | As the fields; the widget can't shrink off screen |
| Release                 | One undo step, saved                             |
| Images                  | No edge handles; see cropping under For later    |

## Appearing and disappearing

Widgets fade and grow in, and fade and shrink out, using `Transition` as the menus do ([Transitions.md](Transitions.md)).

| Case                                        | Animation          |
|---------------------------------------------|--------------------|
| Added, duplicated or dropped                | Grows in           |
| Deleted                                     | Shrinks out        |
| Undo or redo of any of these                | The matching one   |
| Start of the game                           | None               |
| While shrinking out                         | Can't be clicked   |

- Grows and shrinks around the widget's middle.
- Only the look changes: the saved position and scale are never touched.
- What a widget draws goes in its `Content` child, which is what animates.

## Iterations

| #  | Build                                         | Check                                          |
|----|-----------------------------------------------|------------------------------------------------|
| 1  | Top bar stays while edit mode is on           | Stays and hides with the toggle                |
| 2  | `CenteredPosition`, used by `Center on screen` | Centring works as before                      |
| 3  | `Add widget` with chat and log                | Appear centred; undo and restart work          |
| 4  | `Image` entry with its modal                  | Explains; closes on `OK`                       |
| 5  | `SpaceWidget` and `Game space` entry          | Lines up with the game capture in OBS          |
| 5b | Stripes and label on the game space           | Size and ratio follow while scaling            |
| 6  | `NumberField`, in a `Properties` panel for scale | Typing scales; limits hold                  |
| 7  | Optional slider, on for scale                 | Live; one undo per drag                        |
| 8  | Width and height for chat, log and space      | Box resizes; text rewraps; survives restart    |
| 8b | Handles on the edges of chat, log and space | Dragging resizes; one undo per drag |
| 9  | `TextField`                                   | Changing the channel switches chat; undo works |
| 10 | Fade and grow or shrink                       | Every add and remove animates, undo included   |

## Open questions

| Question                                     | Suggestion                                        | Iteration |
|----------------------------------------------|---------------------------------------------------|-----------|
| `Add widget` hidden or greyed out when off?  | Hidden                                            | 3         |
| More than one chat or log?                   | Allowed, as `Duplicate` already does              | 3         |

## For later

| Item                              | Note                                                  |
|-----------------------------------|-------------------------------------------------------|
| `Show log` toggle                 | Step 4 of [LogWidget.md](LogWidget.md)                |
| Pop-up when a drop is refused     | Only a log warning for now                            |
| Handles on the other corners      | A large widget's only handle can be off screen        |
| Selecting several widgets         |                                                       |
| Undo and redo buttons             | Hotkeys only for now                                  |
| Crop images by their edges        | Hides part of the picture, without stretching it      |
| Hide widgets                      | Without deleting them                                 |
| List of the active widgets        | Drag to reorder; group; hide and show                 |
