# Spec: Transparent Mode

Status: agreed. Iteration 1 done.

A toggle that makes the overlay's background transparent, so OBS can place it
**above** the gameplay. Based on the test in [FrontWindow.md](FrontWindow.md).

```
OBS sources, top to bottom          OBS sources, top to bottom
├── Game capture                    ├── Overlay       transparent mode
└── Overlay       normal, as now    └── Game capture
```

## Behaviour

| Case | Result |
|------|--------|
| Where the toggle is | Top bar, right of `Edit mode`: `Transparent` |
| On | Only widgets and UI are drawn; the rest shows what is behind |
| Off | As now |
| After restart or rebuild | Remembered |
| Clicks on empty areas | Still reach the overlay, not what is behind |
| Using another program | Tab to it; OBS still captures the overlay |
| Widgets | All stay as they are. Remove background images and `Game space` yourself |

## How

| Piece | Job |
|-------|-----|
| Project: `window/per_pixel_transparency/allowed` | On. Allows it; changes nothing by itself |
| `GetWindow().Transparent` and `TransparentBg` | Switched while running, so no relaunch |
| `user://config.cfg`, `[window] transparent` | Remembers it, through `ConfigLoader` |
| `TopBarContent` | The button, a `ToggleButton` |

Embedded subwindows stay on, so popups work as now.

## OBS

| Setting | Value |
|---------|-------|
| Source | Window Capture |
| Capture Method | `Windows 10 (1903 and up)` |
| Order | Above the game capture |

## Not yet proven

The test used a second, borderless window. Iteration 1 checks the main window.

| Risk | If so |
|------|-------|
| Fullscreen mode isn't transparent | A borderless window the size of the screen |
| Switching while running doesn't work | The toggle restarts the game |
| Frosted menus look wrong over empty areas | Solid menu backgrounds in this mode |

## Iterations

| #    | Build | Check |
|------|-------|-------|
| 1    | Project setting and toggle, not yet saved | Switches both ways; OBS shows the game through; menus, modals and tooltips look right |
| ➡️ 2 | Save it in the config | Survives restart and rebuild; OBS picks the window up |

## Later, each with its own spec

| Step | Note |
|------|------|
| Presets | Save and switch layouts. Image cleanup must then check every preset, or it deletes images |
| Second instance | One in front, one behind. Needs its own preset and window title |
