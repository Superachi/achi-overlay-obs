# Spec: Hover Tooltips

Status: all 3 iterations done. Godot's built-in tooltip is since replaced by our own, see [Animation.md](Animation.md).

A small box with a short explanation, shown when the mouse rests on something.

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

The box is a solid colour. Changes to its look belong to [Styling.md](Styling.md).

## Texts

| Item        | Tooltip                |
|-------------|------------------------|
| `View`      | View options           |
| `Edit mode` | Arrange the overlay    |
| `↓`         | Send behind other windows |
| `_`         | Minimize               |
| `X`         | Close the overlay      |

## One description for every item

A `MenuEntry` describes an item, tooltip included. Whatever shows it sets the tooltip itself.

```csharp
public record MenuEntry(string Label, Action OnPressed = null,
    MenuEntry[] Children = null, string Tooltip = null);
```

```
                 ┌──> ActionButton      sets TooltipText
MenuEntry ───────┼──> Dropdown          sets TooltipText (Children = its menu)
                 └──> line in a menu    sets SetItemTooltip
```

```csharp
var close = new ActionButton(new MenuEntry("X", Quit, Tooltip: "Close the overlay"));
```

`ActionButton` and `Dropdown` take a `MenuEntry` instead of separate text and action. No tooltip means none is shown.

OBS captures the window, so tooltips show on stream.

## Iterations

| # | Build                            | Check                                     |
|---|----------------------------------|-------------------------------------------|
| 1 | Tooltips on the bar's buttons    | Text shows; right-edge tooltips stay on screen |
| 2 | `Tooltip` in `MenuEntry`; buttons and dropdowns built from it | Bar tooltips work as before |
| 3 | Tooltips on menu lines           | Show in menus and submenus                |

The bottom edge can only be checked once something sits near it, such as a widget in edit mode.

## Known limitation

| Case | Result |
|---|---|
| Menu line that opens a submenu | No tooltip shows; left as is, the arrow explains the line (cause not confirmed) |

## Later changes

- Settings in the config menus have tooltips too: see [ConfigPanels.md](../code-style/ConfigPanels.md) and issue #3.
- `Tooltip` wraps text longer than about 300 px.
