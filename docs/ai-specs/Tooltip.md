# Spec: Hover Tooltips

Status: iteration 1 of 2 done.

A see-through box with a short explanation, shown when the mouse rests on something.

## Built into Godot

Every `Control` has `TooltipText`, and menu items have `PopupMenu.SetItemTooltip`. Godot creates and places the box, so we write no tooltip class.

```
cursor ┐                                   ┌ cursor
       ▼                                   ▼
       ┌───────────────┐   ┌───────────────┐
       │ relevant text │   │ relevant text │
       └───────────────┘   └───────────────┘
          normally           near the right edge
```

## Behaviour

| Case                  | Result                           | Provided by                    |
|-----------------------|----------------------------------|--------------------------------|
| Mouse rests on a thing | Tooltip after 0.5 s             | Project setting `gui/timers/tooltip_delay_sec` |
| Normal position       | Below and right of the cursor    | Godot, with a small offset     |
| Too close to the right | Opens to the left               | Godot                          |
| Too close to the bottom | Opens upwards                  | Godot, to be checked           |
| Mouse moves away      | Tooltip hides                    | Godot                          |

If the edge behaviour is not good enough, we then decide how to place it ourselves.

## Look

Godot's default tooltip is already see-through, so we leave it. Changes to its look belong to [Styling.md](Styling.md).

## Texts

| Item        | Tooltip                |
|-------------|------------------------|
| `View`      | View options           |
| `Edit mode` | Arrange the overlay    |
| `↓`         | Send behind other windows |
| `_`         | Minimize               |
| `X`         | Close the overlay      |

`ActionButton`, `Dropdown` and `MenuEntry` get an optional tooltip.

OBS captures the window, so tooltips show on stream.

## Iterations

| # | Build                            | Check                                     |
|---|----------------------------------|-------------------------------------------|
| 1 | Tooltips on the bar's buttons    | Text shows; right-edge tooltips stay on screen |
| 2 | Tooltips on menu entries         | Show in menus and submenus                |

The bottom edge can only be checked once something sits near it, such as a widget in edit mode.
