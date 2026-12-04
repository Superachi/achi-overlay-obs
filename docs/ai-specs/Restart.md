# Spec: Restart Button

Status: all 3 iterations done.

Restart without rebuilding, for changes to `config.cfg` or `layout.cfg`. Builds on [Rebuild.md](Rebuild.md).

```
top bar button ──> modal: [Cancel] [Restart] [Rebuild]
                                       │         │
                    restart-game.ps1 -NoBuild    restart-game.ps1 (as now)
```

## Changes

| Where              | Change                                                          |
|--------------------|-----------------------------------------------------------------|
| `restart-game.ps1` | New `-NoBuild` switch: skips import and build                   |
| `Rebuild.cs`       | `Start` takes whether to build, and passes `-NoBuild` if not    |
| `Modal`            | Can be given the three buttons (its constructor already allows this) |
| `TopBarContent`    | The modal gets a `Restart` button; title and text cover both    |

## Behaviour

| Case          | Result                                                         |
|---------------|----------------------------------------------------------------|
| `Restart`     | Game closes and starts again with the last build               |
| `Rebuild`     | As now                                                         |
| Modal title   | `Restart the overlay`                                          |
| Modal message | The overlay will disappear from your stream. Rebuild is only needed after code or asset changes. |
| Last build    | Below the message: `Last build: 14:32, 12 minutes ago.` The date too if not today |
| Its source    | When the built `.dll` was written; a build with only asset changes leaves it |
| Button colour | `Restart` and `Rebuild` hover red                              |
| Tooltip       | `Restart or rebuild`                                           |
| Not Windows   | No button, as now                                              |

OBS loses the picture here too, only for less time. The limitations in [Rebuild.md](Rebuild.md) apply.

## Iterations

| # | Build                         | Check                                                  |
|---|-------------------------------|--------------------------------------------------------|
| 1 | `-NoBuild`, run by hand       | The game comes back without a build in the console     |
| 2 | `Restart` button in the modal | A change in `layout.cfg` shows after clicking it       |
| 3 | Last build time in the modal | It is recent after a rebuild, unchanged after a restart |

## Not included

- Reloading config or layout without restarting
