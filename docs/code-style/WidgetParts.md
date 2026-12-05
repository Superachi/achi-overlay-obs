# Widget Parts

Reusable pieces a widget or part of one can use.

## Enter and exit motion (`frontend/widgets/motion/`)

One shared way for something to come and go: fade, grow, slide, bulge, with a
duration and an optional sound.

| Piece          | Job                                                                 |
|----------------|---------------------------------------------------------------------|
| `Motion`       | Settings of one direction; `Load`/`Save(file, section)`             |
| `MotionPlayer` | Plays a `Motion` on a `Control`; `Finished` signal; can turn around |
| `MotionRows`   | The settings rows for a config tab, undoable                        |

### Using it

| Step | Do                                                                                   |
|------|--------------------------------------------------------------------------------------|
| 1    | Keep `Motion Enter = new("enter")` and `Motion Exit = new("exit")`; load and save them |
| 2    | Add a `MotionPlayer(control)` to the tree; set `Rest` if the control isn't at (0, 0) |
| 3    | `player.Play(Enter, true)` to come in, `player.Play(Exit, false)` to leave           |
| 4    | `player.Snap(true/false)` to jump to shown or gone                                   |
| 5    | Put `MotionRows.Create(widget, actions, motion, "Slide from")` in a `ConfigTab`      |

| Rule  | Detail                                                                        |
|-------|-------------------------------------------------------------------------------|
| Target | Animate `Content` or a child, never the widget: its position and scale are saved |
| Sounds | Saved as `enter_sound`, `exit_sound`: `LayoutCleanup` knows both keys           |
| Turn around | Playing the other way mid-motion continues from where it is              |

### Adding an effect

| Step | Do                                                                    |
|------|-----------------------------------------------------------------------|
| 1    | A property in `Motion`, with its `Load` and `Save`                    |
| 2    | A row in `MotionRows`, with a tooltip                                 |
| 3    | A few lines in `MotionPlayer.Apply`                                   |

### Not replaced

| Kind          | Stays                                           |
|---------------|-------------------------------------------------|
| `Transition`  | UI                                              |
| `ChatMotion`  | The chat (uses speeds, not durations)           |

### Try it

Edit mode, `Add widget` > `Test` > `Motion test`, then `Properties`.
