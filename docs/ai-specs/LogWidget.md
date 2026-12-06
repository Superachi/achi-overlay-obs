# Spec: Log Widget

Superseded in part by [#40](https://github.com/Superachi/achi-overlay-obs/issues/40): the widget now lives in `frontend/widgets/log/`. See [Logging.md](../code-style/Logging.md) for how it works today.

Status: iteration 1 done, iteration 2 built but not yet checked.

Shows the game's log lines on the overlay, to make testing easier. Builds on [Widget.md](Widget.md).

```
Log.Info / Warning / Error ──┬──> Godot output (as now)
                             └──> recent lines + event ──> LogWidget
```

```
┌──────────────────────────────────────────────┐
│ 20:14:02 [EditMode.cs:11] edit mode on       │
│ 20:14:05 [ImageContent.cs:34] "a.txt" is ... │  warning: yellow
│ 20:14:09 [LayoutLoader.cs:98] Could not ...  │  error: red
└──────────────────────────────────────────────┘  newest at the bottom
```

## Pieces

| Piece       | Change                                                          |
|-------------|-----------------------------------------------------------------|
| `Log`       | Also keeps the last 100 lines and raises an event per line       |
| `LogWidget` | New `OverlayWidget`, type `log`, in `frontend/widgets/`          |
| Text        | One `RichTextLabel` (Godot), which can follow the newest line    |

- Kept lines mean that startup messages show too.
- Lines are added as plain text, never as BBCode: they can contain viewers' chat.
- Only lines that go through `Log` show, not Godot's own errors or crashes.

## Settings in `layout.cfg`

```ini
[log]
type="log"
position=Vector2(30, 60)
scale=1.0
layer=20
width=700
height=250
visible=false
```

## Behaviour

| Case                  | Result                                       |
|-----------------------|----------------------------------------------|
| No `[log]` section    | A hidden log widget with the defaults        |
| `View` > `Show log`   | Shows or hides it, and saves `visible`       |
| Box is full           | Oldest lines scroll out                      |
| Long line             | Wraps                                        |
| Background            | Dark, see-through, from `theme.tres`         |
| Edit mode             | Moved and scaled like any widget             |

**On stream:** OBS captures the window, so viewers see the log while it is shown.
It can include chat messages and file paths with your Windows user name. Hidden by default.

## Iterations

| # | Build                                     | Check                                        |
|---|-------------------------------------------|----------------------------------------------|
| 1 | `Log` keeps lines and raises an event     | It builds; output is unchanged               |
| 2 | `LogWidget` with a `[log]` section added by hand | Startup lines show; new ones appear   |
| 3 | Colours for warnings and errors           | A dropped `.txt` file gives a yellow line    |
| 4 | `Show log` in the `View` menu, saved      | Toggles; the choice survives a restart       |

## Open questions

| Question                         | Suggestion                                  |
|----------------------------------|---------------------------------------------|
| Show chat messages in the log?   | Yes, as now; filtering can come later       |

## Not included

- Filtering, searching, copying text
- Scrolling back with the mouse
- Writing our own log file
