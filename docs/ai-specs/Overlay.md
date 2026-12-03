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

## Part 2 (later): Arrange at runtime

| Topic    | Idea                                                  |
|----------|-------------------------------------------------------|
| Editing  | Toggle an edit mode, drag elements into place         |
| Saving   | Like a save file: `user://layout.cfg` with `ConfigFile` |
| Loading  | Applied at startup, defaults if missing               |
| Per item | Position, size                                        |

## Open questions

| Question                                                     | Affects |
|--------------------------------------------------------------|---------|
| Where and how large is the game on the canvas?               | Part 1  |
| One monitor or two? Which one gets the overlay?              | Part 1  |
| How is edit mode toggled?                                    | Part 2  |
| One layout, or several named ones?                           | Part 2  |
