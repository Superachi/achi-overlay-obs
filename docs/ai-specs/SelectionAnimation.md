# Spec: Selection Animation

Status: both iterations done.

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
| Deselected, deleted or edit mode off         | Gone at once, as today          |
| Dragged, scaled or resized while playing     | Plays on, following the widget  |
| Handle pressed before it has appeared        | Works                           |
| On stream                                    | Shows, as the outline does      |

## How

| Piece          | Change                                                              |
|----------------|---------------------------------------------------------------------|
| `SelectionBox` | Starts the animation when `Target` changes                          |
| New `SelectionOutline` | A child `Control` in `frontend/edit/`; draws both 2 px lines up to a `SmoothValue` progress from 0 to 1. Replaces the `SelectionBox` stylebox |
| Outline colour | `Palette.Accent`, as now                                            |
| Pop            | `Transition` on the tag and each handle, with a new style `TransitionStyle.PopIn` (from 0) |
| Edge handles   | `Transition` sets visibility, so `SelectionBox` no longer sets `Visible` on them every frame |

## Iterations

| #    | Build                        | Check                                              |
|------|------------------------------|----------------------------------------------------|
| 1    | `SelectionOutline`, tracing  | Traces on each new selection; ends looking as now  |
| 2    | Pop of the tag and handles   | Pops after the trace; no edge handles on widgets that can't resize |

## Open questions

| Question                         | Proposal                                          |
|----------------------------------|---------------------------------------------------|
| Handles overshoot, then settle?  | No: same smoothing as the rest of the UI          |
| Handles one after another?       | No: all together                                  |
| Animate deselecting too?         | No: it should not linger                          |

## Not included

- Sounds
- Animating the widget itself
