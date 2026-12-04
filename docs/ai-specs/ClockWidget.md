# Spec: Clock Widget

Status: both iterations done.

A black see-through box with the current time in it. The box and the text each have
their own transparency. Builds on [Widget.md](Widget.md) and [WidgetEffects.md](WidgetEffects.md).

```
┌───────────────┐   ┌ Clock 1 ───────────────────────── [X] ┐
│     20:14     │   │ ↻ Scale              [ 1.00 ]  ──●─── │
└───────────────┘   │ ↻ Box transparency   [ 0.30 ]  ──●─── │
                    │ ↻ Text transparency  [ 0.00 ]  ●───── │
                    │ ↻ Dim                [ 0.00 ]  ●───── │
                    └───────────────────────────────────────┘
```

## Widget

| Topic    | Choice                                                         |
|----------|----------------------------------------------------------------|
| Class    | `ClockWidget : OverlayWidget`, type `clock`                        |
| Added by | `Add widget` > `Clock`                                         |
| Time     | The PC's local time, 24-hour, `HH:mm` (`Time` in Godot)        |
| Text     | White, centred, fixed font size; use Scale for a bigger clock  |
| Box      | Black; looks are `ClockPanel` and `ClockLabel` in `theme.tres` |
| Size     | Fixed at 200 x 80: no width or height settings                  |
| Flip     | Neither way                                                    |

## Settings

0 is solid, 1 is invisible. Both are sliders with a step of 0.01.

| Setting           | Default | Saved as            |
|-------------------|---------|---------------------|
| Box transparency  | 0.3     | `box_transparency`  |
| Text transparency | 0       | `text_transparency` |

| Case                      | Result                                                  |
|---------------------------|---------------------------------------------------------|
| Slider, typing, wheel     | As the other numbers: live preview, undo and redo       |
| Reset button              | Back to the default above                               |
| Both at 1                 | Invisible, still selectable in edit mode                |
| Out of range in the file  | Clamped                                                 |
| General `Transparency`    | No row for a clock; not saved, and ignored in the file  |
| Dim, fade and pop effects | Work as on other widgets                                |

## Changes to existing code

| Piece           | Change                                                                |
|-----------------|-----------------------------------------------------------------------|
| `OverlayWidget` | `HasTransparency`, true by default, like `CanFlipHorizontally`        |
| `WidgetActions` | Leaves out the `Transparency` row when false; adds the two clock rows |
| `FieldStart`    | Wider labels if `Text transparency` doesn't fit                       |
| `LayoutLoader`  | Creates `clock`                                                       |
| `TopBarContent` | `Clock` in `Add widget`                                               |

## Iterations

| #    | Build                                    | Check                                          |
|------|------------------------------------------|------------------------------------------------|
| 1    | `ClockWidget`, in the `Add widget` menu  | Right time, changes on the minute; survives a restart |
| 2    | The two transparencies, general one gone | Each works alone; undo, reset, duplicate       |

## Not included

- Date, time zones, other fonts or colours
