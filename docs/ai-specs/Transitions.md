# Spec: One Place for Transitions

Status: all 5 iterations done.

Put the appear and disappear animation in one class. Builds on [Animation.md](Animation.md).
A refactor: nothing should look different.

## Today

`SmoothValue` is shared, but each element maps it to the screen itself.

| Element           | Fade | Grow from | Slide        | Speed | Own copy of the code |
|-------------------|------|-----------|--------------|-------|----------------------|
| `PopupList`       | Yes  | 0.8       |              | 20    | Yes                  |
| `Tooltip`         | Yes  | 0.8       |              | 20    | Yes                  |
| `PropertiesPanel` | Yes  | 0.8       |              | 20    | Yes                  |
| `Modal`           | Yes  |           | 60 px above  | 20    | Yes                  |
| `TopBar`          |      |           | Own height   | 15    | Yes                  |
| `ActionButton`    |      | 1 to 0.9  |              | 30    | A press, not a transition |

## `Transition`

A node added to the control it animates, in `frontend/ui/animation/`.

```
owner ──Show()/Hide()──> Transition ──each frame──> target's alpha, scale, position
                              └──Hidden event──> owner may free itself
```

```csharp
public record TransitionStyle(float Speed = 20, bool Fade = true,
	float FromScale = 1, Vector2 SlideFrom = default);

// Shared styles, so elements that should match do match.
TransitionStyle.Pop     // fade, grow from 0.8
TransitionStyle.Drop    // fade, slide from 60 px above

var transition = Transition.Attach(panel, TransitionStyle.Pop);
transition.Show();
```

| Setting     | Meaning                                                              |
|-------------|----------------------------------------------------------------------|
| `Speed`     | Higher arrives sooner                                                |
| `Fade`      | Whether the alpha goes from 0 to 1                                   |
| `FromScale` | Size to grow from; 1 means no growing                                |
| `SlideFrom` | Offset it comes from; direction and distance in one value            |

For a direction given as an angle: `Vector2.FromAngle(Mathf.DegToRad(angle)) * distance`.

| `Transition` also handles               | Today                                   |
|-----------------------------------------|-----------------------------------------|
| Unseen until the first frame            | Repeated per element                    |
| Hidden once fully out                   | Repeated per element                    |
| Clicks pass through while going out     | Only `PopupList` and the panel          |
| Reversing midway                        | From `SmoothValue`                      |

**Stays with the owner:** where the control rests, which corner it grows from, and when to
show or hide. For a slide, the owner tells the transition the resting position.

## Iterations

| #    | Build                                       | Check                                 |
|------|---------------------------------------------|---------------------------------------|
| 1    | `Transition`, used by `PropertiesPanel`     | Looks as before                       |
| 2    | `PopupList` and `Tooltip`                   | Menus, submenus, tooltips as before   |
| 3    | Slide: `Modal`                              | Slides and fades as before            |
| 4    | `TopBar`                                    | Glides as before; reversing is smooth |
| 5    | `ActionButton.SetShown`, used by `Add widget` | Fades and grows with the edit toggle |

## Widgets later

Step 10 of [EditMode2.md](EditMode2.md) should use this, so do this spec first.
A widget's `Scale` and `Position` are saved values, so the transition must animate what is
drawn inside the widget, never the widget itself.

## Open questions

| Question                                     | Suggestion                              |
|----------------------------------------------|-----------------------------------------|
| An angle setting instead of `SlideFrom`?     | No: one `Vector2` covers it             |
| Styles editable without code (`.tres`)?      | Not yet; constants are enough           |
| Include the button press?                    | No, it is a different kind of animation |

## Not included

- New animations or changed timings
- Easing curves other than `SmoothValue`'s
