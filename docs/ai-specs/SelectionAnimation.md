# Spec: Selection Animation

Status: all 3 iterations done.

Selecting a widget traces its outline first, then the tag and handles pop in.
Builds on [Transitions.md](Transitions.md) and [WidgetTitles.md](WidgetTitles.md).

## Timeline

```
0 s                    ~0.15 s                     ~0.5 s
├── outline traces ───────┤┄┄ settles
                          ├── tag + handles pop ──────┤
```

Two lines at once, each covering half the outline:

```
 A ■━━━━━━━━━━━━━━━━━▶┓        A: from the top left, right, then down
   ▲                  ┃        B: from the bottom right, left, then up
   ┃                  ▼
   ┗◀━━━━━━━━━━━━━━━━━■ B      Each ends where the other started
```

| Part    | Animation                          | Timing                             |
|---------|------------------------------------|------------------------------------|
| Outline | Both lines glide to a halt (`SmoothValue`, speed 20) | The same for every widget size |
| Handles | Fade, grow from 0 around centre    | Together, once the trace is at 95% |
| Tag     | Fade, grow from 0 from bottom left | Same moment (top left when inside) |

One progress value covers a line's whole path, so it keeps its pace around the corner.

## When

| Case                                         | Result                          |
|----------------------------------------------|---------------------------------|
| A widget becomes selected (click, right-click, add, duplicate) | Plays |
| Selection moves to another widget            | Plays on the new one            |
| The selected widget is clicked again         | Nothing                         |
| Deselected or deleted                        | Plays the end animation         |
| Edit mode off                                | Gone at once                    |
| Dragged, scaled or resized while playing     | Plays on, following the widget  |
| Handle pressed before it has appeared        | Works                           |
| On stream                                    | Shows, as the outline does      |

## Deselect

The selection animation backwards and quicker (speed 35 instead of 20), on the widget
that loses the selection.

```
├── tag + handles shrink out ──┤── lines retract to where they started ──┤
```

| Case                                  | Result                                     |
|---------------------------------------|--------------------------------------------|
| Selection moves to another widget     | Old one ends while the new one starts      |
| Selected again while ending           | Old animation dropped, starts anew         |
| Deselected before fully traced        | Retracts from where it got to              |
| Widget moves or is deleted meanwhile  | Follows it; plays out                      |
| Clicks on the ending handles          | Ignored                                    |

## How

| Piece          | Change                                                              |
|----------------|---------------------------------------------------------------------|
| `Selection`    | New: holds which widget is selected, and the boxes |
| `SelectionBox` | One per selection: keeps its widget, and frees itself after the end animation |
| `EditMode`     | Makes a new `SelectionBox` for each selection, and tells the old one to end |
| New `SelectionOutline` | A child `Control` in `frontend/edit/selection/`; draws both 2 px lines up to a `SmoothValue` progress from 0 to 1. Replaces the `SelectionBox` stylebox |
| Outline colour | `Palette.Accent`, as now                                            |
| Pop            | `Transition` on the tag and each handle, with a new style `TransitionStyle.PopIn` (from 0) |
| Edge handles   | `Transition` sets visibility, so `SelectionBox` no longer sets `Visible` on them every frame |

## Iterations

| #    | Build                        | Check                                              |
|------|------------------------------|----------------------------------------------------|
| 1    | `SelectionOutline`, tracing  | Traces on each new selection; ends looking as now  |
| 2    | Pop of the tag and handles   | Pops after the trace; no edge handles on widgets that can't resize |
| 3    | Deselect animation           | Plays on deselect, switch and delete; fast clicking leaves nothing behind |

## Open questions

| Question                         | Proposal                                          |
|----------------------------------|---------------------------------------------------|
| Handles overshoot, then settle?  | No: same smoothing as the rest of the UI          |
| Handles one after another?       | No: all together                                  |
| End: all at once instead?        | No: reverse order, mirroring the start            |

## Not included

- Sounds
- Animating the widget itself, such as a bulge on selection
