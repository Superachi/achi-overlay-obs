# Spec: UI Animation (Styling Part 2)

Status: iteration 4 of 5 done.

Animate the top bar, buttons, dropdowns and tooltips. They should look close to [Styling.md](Styling.md) as it is now.

## Animations

| Element           | Animation                               | Closing / release       |
|-------------------|-----------------------------------------|-------------------------|
| Top bar           | Glides in from above, smoothing to a stop | After 0.5 s off the bar, glides out |
| Button            | Shrinks to 0.9 on click                 | Grows back to 1.0       |
| Dropdown, submenu | Fades in and grows from 0.8 to 1.0      | Fades out (proposal)    |
| Tooltip           | Fades in and grows from 0.8 to 1.0      | Fades out (proposal)    |

## Smoothing: one reusable class

```
SmoothValue (current, target, speed) ──Update(delta)──> Mathf.Lerp toward target
```

```csharp
weight = 1 - Mathf.Exp(-speed * delta);   // same speed at any frame rate
current = Mathf.Lerp(current, target, weight);
```

| Topic    | Choice                                                         |
|----------|----------------------------------------------------------------|
| Location | `backend/components/SmoothValue.cs`                            |
| Use      | 0 to 1 "progress" per element, mapped to position, scale, alpha |
| End      | Snaps to the target when very close                            |

Godot's `Tween` could do this too; `SmoothValue` is preferred as it can change target midway and is our own to reuse.

## Nodes

| New node       | Replaces                | Why                                              |
|----------------|-------------------------|--------------------------------------------------|
| `ActionButton` | itself, restructured    | Containers reset a child's scale, so a fixed outer slot holds a themed `Button` that scales |
| `PopupList`    | `PopupMenu`             | `PopupMenu` is a window that draws its own lines; hard to fade and scale |
| `Tooltip`      | Godot's `TooltipText`   | So we control its animation                      |

`MenuEntry` stays as it is, so [Main.cs](../../Main.cs) hardly changes.

## What we must now do ourselves

| Was free with Godot                    | Our version                         |
|----------------------------------------|-------------------------------------|
| Menu closes on outside click           | Same                                |
| Submenu opens on hover                 | Same                                |
| Menu and tooltip stay on screen        | Open to the other side near an edge |
| Tooltip after 0.5 s, hides on leave    | Same                                |
| Keyboard navigation in menus           | Dropped                             |

## Iterations

| # | Build                                    | Check                                      |
|---|------------------------------------------|--------------------------------------------|
| 1 | `SmoothValue`, gliding top bar           | Glides both ways; reversing midway is smooth |
| 2 | Shrinking `ActionButton`                 | Looks as now; shrinks on click; bar layout stays still |
| 3 | `PopupList`, one level, animated         | Opens, runs actions, closes on outside click; icons show |
| 4 | Submenus                                 | Open on hover at any depth, on screen      |
| 5 | Own `Tooltip`, animated                  | Buttons and menu lines; stays on screen    |

## Not included

- Animating overlay widgets (chat, images)
- Keyboard navigation, sounds
