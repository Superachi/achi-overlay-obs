# Spec: Overlay Window and Layout

Status: part 1 done. Part 2 not started.

## Part 1: Fullscreen window for OBS

```
OBS sources, top to bottom
├── Game capture      smaller than the canvas
└── Godot overlay     fills the canvas, shows around the game
```

- No transparency or color key needed: the overlay is the backdrop.
- Chat and other elements must sit outside the game's area.

| Project setting (`display/window/...`) | Value          | Why                                       |
|----------------------------------------|----------------|-------------------------------------------|
| `size/mode`                            | Fullscreen     | Not Exclusive Fullscreen: easier to capture |
| `size/viewport_width`                  | 1920           | Fixed coordinates to arrange against      |
| `size/viewport_height`                 | 1080           | Same                                      |
| `stretch/mode`                         | `canvas_items` | Layout scales with the screen             |

| # | Build                               | Check                                             |
|---|-------------------------------------|---------------------------------------------------|
| 1 | Settings above, set in Godot        | Game fills the screen, chat still fits            |
| 2 | Window Capture in OBS, below the game | Chat updates in preview while the game covers the window |

Note: turn off "Embed Game on Next Play" in the editor, or it won't open fullscreen.

## Reference layout

An idea of the target, not fixed. Pixel values are estimates on 1920x1080.

```
┌─────────────────────────────────────────────────┐
│ background art                                  │
│  ┌──────────────────────────────┐               │
│  │ game capture (OBS, on top)   │     art       │
│  │ ~1465x830 at (30, 80)        │               │
│  │                              │  ┌──────────┐ │
│  │                              │  │ chat     │ │
│  └──────────────────────────────┘  │ ~395 wide│ │
│  [img] [img] [img] [img]   handles └──────────┘ │
└─────────────────────────────────────────────────┘
```

## Part 2 (later): Configurable elements

Everything Godot draws is a widget: movable, scalable, layered. See [Widget.md](Widget.md).

```
user://layouts/autosave.cfg ──load──> elements ──> screen
        ▲                                │
        └──────────save────── edit at runtime
```

The file is now the autosave slot, next to named manual saves: see [Layouts](../Layouts.md).

| # | Build (after the widget iterations)  | Check                              |
|---|--------------------------------------|------------------------------------|
| 1 | `ImageWidget`                        | Images show, layered as configured |
| 2 | Edit mode: drag and scale            | Widgets follow the mouse           |
| 3 | Change layers and save in edit mode  | Layout survives a restart          |

- Missing file or value: use defaults.
- The game capture is an OBS source, so Godot can't layer anything above it. Accepted for now.
- If ever needed (unlikely): a second, chroma-keyed window or game instance above the gameplay.
- Godot doesn't have to do everything: OBS sources and add-ons can also render over the gameplay.

## Open questions

| Question                                                   | Affects   |
|------------------------------------------------------------|-----------|
| How is edit mode toggled?                                  | Edit mode |
| One layout, or several named ones? (starting with one)     | Later     |
| How are new images added: edit the file, or drag and drop? | Images    |
| Chat as cards (name above text, badges), as in the mock?   | Later     |
