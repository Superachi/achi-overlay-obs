# Spec: Movable Top Bar

Status: iterations 1 and 2 built but not yet checked by hand.

Drag the bar to the bottom of the screen, to see and arrange what is at the top, much like
the Windows taskbar. Builds on [TopBar.md](TopBar.md) and [Transitions.md](Transitions.md).

```
┌──────────────────────────┐        ┌──────────────────────────┐
│ ░░░░░░░░ bar ░░░░░░░░░░░ │  drag  │              ▲ lists     │
│        ▼ lists open down │  ───>  │                open up   │
│                          │  <───  │ ░░░░░░░░ bar ░░░░░░░░░░░ │
└──────────────────────────┘        └──────────────────────────┘
        hides upwards                      hides downwards
```

## Dragging

| Case                              | Result                                                    |
|-----------------------------------|-----------------------------------------------------------|
| Press on an empty part of the bar | A drag can start. Buttons behave as before                |
| Move 8 px with the button held    | Dragging: an up-down icon follows the cursor              |
| While dragging                    | The bar stays shown; open lists close                     |
| Release within 150 px of the other edge | The bar leaves the old edge and glides in at the new one |
| Release anywhere else             | Nothing changes                                           |
| `Escape` or right click           | Drag cancelled                                            |
| Edit mode off                     | Dragging works too                                        |

## Behaviour at the bottom

Everything mirrors the top.

| Topic           | At the top                | At the bottom                |
|-----------------|---------------------------|------------------------------|
| Shows when      | Mouse within 40 px of top | Mouse within 40 px of bottom |
| Hides           | Glides up                 | Glides down                  |
| Dropdowns       | Open below their button   | Open above their button      |
| Submenus        | Stay on screen, as now    | Same                         |
| Tooltips        | Flip at edges, as now     | Same                         |
| Widgets under it | Can't be clicked there   | Same                         |

## Saving

| Topic   | Choice                                                |
|---------|-------------------------------------------------------|
| Where   | `user://config.cfg`, `[topbar] edge="top"` or `"bottom"` |
| Missing or unknown | Top                                        |
| Undo    | Not part of the edit history: it is not a widget      |

## Changes

| Where          | Change                                                      |
|----------------|-------------------------------------------------------------|
| `TopBar`       | Knows its edge; show zone, resting place and slide follow it |
| `Transition`   | The slide direction can be changed after attaching          |
| `Dropdown`     | Opens upwards when there is no room below                   |
| New drag class | Press, threshold, icon, release; keeps `TopBar` small       |
| `ConfigLoader` | Reads and saves the edge                                    |

## Iterations

| #    | Build                                    | Check                                           |
|------|------------------------------------------|-------------------------------------------------|
| ➡️ 1 | Bar can sit at the bottom, set in `config.cfg` | Shows, hides and opens lists correctly    |
| 2    | Dragging it, with the icon               | Snaps to either edge; buttons still click       |
| 3    | Dragging saves the edge                  | Stays there after restart                       |

## Open questions

| Question                       | Suggestion                                                  |
|--------------------------------|-------------------------------------------------------------|
| Where can it be grabbed?       | Empty parts only, so a button press is never taken as a drag |
| Which icon?                    | A simple up-down arrow of our own, in the icons folder       |
| Show where it will land?       | Not yet; add a faint outline later if it feels unclear       |
| Left and right edges?          | No                                                           |

## Not included

- Auto-hide on or off setting
- Rearranging the buttons
