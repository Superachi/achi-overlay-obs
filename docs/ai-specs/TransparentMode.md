# Spec: Transparent Mode

Status: done.

A toggle that makes the overlay's background transparent, so OBS can place it
**above** the gameplay. Based on the test in [FrontWindow.md](FrontWindow.md).

```
OBS sources, top to bottom          OBS sources, top to bottom
├── Game capture                    ├── Overlay       transparent mode
└── Overlay       normal, as now    └── Game capture
```

## Background panel

The `Background` button opens a floating panel, replacing the dropdown's four choices.

```
┌ ⚙ Background ───────────────────── ✕ ┐
├──────────────────────────────────────┤
│ [General]  Pattern                   │
│ Transparent                 ( on  )  │
│ Clear when unfocused        ( off )  │
│ Fade out delay   ↺  [ 0.5 ]  ──o───  │
│ Fade out time    ↺  [ 0.5 ]  ──o───  │
│ Fade in time     ↺  [ 0.5 ]  ──o───  │
└──────────────────────────────────────┘
```

| Setting | Range | Step | Default | Note |
|---------|-------|------|---------|------|
| Transparent | on, off | | off | Off is the normal background |
| Clear when unfocused | on, off | | off | While another program has focus: transparent, no grid, and edit mode is paused until focus returns. The file picker and files dragged in count as focus. Issue #86 |
| Fade out delay | 0 to 5 s | 0.1 | 0.5 | Time without focus before fading out starts |
| Fade out time | 0 to 5 s | 0.1 | 0.5 | How long fading out takes; 0 is at once |
| Fade in time | 0 to 5 s | 0.1 | 0.5 | How long the background takes to fade back in with the focus |

The panel has two tabs: `General` (the settings above) and `Pattern` (issue #86):

| Setting | Range | Step | Default | Note |
|---------|-------|------|---------|------|
| Style | Grid, Diagonal lines | | Grid | Squares, or stripes leaning like a / |
| Size | 10 to 200 | 1 | 40 | Side of one square or width of one stripe, in pixels at 1920x1080 |
| Transparency | 0 to 1 | 0.01 | 0.5 | 0 is solid, 1 is no pattern, as elsewhere |
| Color 1 | any colour | | #B3B3B3 | Every other square or stripe |
| Color 2 | any colour | | #4D4D4D | The ones in between |

A button, `Match color 2 to color 1`, copies the first into the second.

| Case | Result |
|------|--------|
| Button clicked while open | Panel closes |
| Edit mode off | Panel works too |
| Dragging a slider | Shows the result right away |
| Transparent off | No grid; its two values are kept |
| Undo | Not covered: these are not widget changes |
| Panel and grid on stream | Visible: OBS captures what is drawn |

## Behaviour

| Case | Result |
|------|--------|
| Where it is | Top bar, right of `Edit mode` |
| After restart or rebuild | Remembered |
| Clicks on empty areas | Still reach the overlay, not what is behind |
| Using another program | Tab to it; OBS still captures the overlay |
| Widgets | All stay as they are. Remove background images and `Game space` yourself |

## How

| Piece | Job |
|-------|-----|
| Project: `window/per_pixel_transparency/allowed` | On. Allows it; changes nothing by itself |
| `GetWindow().Transparent` and `TransparentBg` | Switched while running, so no relaunch |
| `user://config.cfg`, `[window]`: the settings | Remembers it, through `ConfigLoader` |
| `TopBarContent` | The button |
| A `FloatingPanel` with `ToggleField` and `NumberField` | The panel, from the existing parts |
| A grid node on a canvas layer below the widgets | Draws the checkerboard |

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
| 2    | Panel and grid | Each setting works; grid stays behind widgets; OBS as expected |
| 3    | Save the settings in the config | Survives restart and rebuild; OBS picks the window up |

## Later, each with its own spec

| Step | Note |
|------|------|
| Presets | Save and switch layouts. Image cleanup must then check every preset, or it deletes images |
| Second instance | One in front, one behind. Needs its own preset and window title |
