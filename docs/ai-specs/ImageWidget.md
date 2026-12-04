# Spec: Image Widget

Status: both iterations done.

Drag a PNG or JPG onto the overlay window and it appears there. Only in edit
mode, and a drop can be undone: see [EditMode.md](EditMode.md). Builds on [Widget.md](Widget.md).

## Flow

```
drop file ──> copy to user://images/ ──> ImageWidget at mouse ──> save to layout.cfg
startup   ──> layout.cfg ──> ImageWidget
```

| Step       | Godot built-in                                     |
|------------|----------------------------------------------------|
| Drop       | `Window.FilesDropped` signal                       |
| Read image | `Image.LoadFromFile`, `ImageTexture.CreateFromImage` |
| Show       | `TextureRect` child of the widget                  |
| Save       | `ConfigFile`                                       |

## Behaviour

| Case                     | Result                                             |
|--------------------------|----------------------------------------------------|
| Position                 | Top-left corner where the file was dropped         |
| Size                     | Original; larger than the canvas is scaled to fit  |
| Layer                    | 0, so below chat (10)                              |
| Id                       | `image_1`, `image_2`, ...                          |
| Same file name again     | New copy gets a number; nothing is overwritten. Planned: reuse identical files, see [Audio.md](Audio.md) |
| Several files at once    | One widget each, slightly offset                   |
| Other file type          | Warning logged, ignored                            |
| File missing at startup  | Warning logged, widget skipped, section kept       |

Why copy: the layout keeps working if the original is moved or deleted.

## In `layout.cfg`

```ini
[image_1]
type="image"
position=Vector2(30, 920)
scale=1.0
layer=0
file="kirby.png"
```

## Until edit mode exists

| To           | Do                                                  |
|--------------|-----------------------------------------------------|
| Move, scale  | `set-config.ps1` with `-Path` to `layout.cfg`, restart |
| Remove       | Delete its section in `layout.cfg`, restart         |

## Iterations

| # | Build                                  | Check                              |
|---|----------------------------------------|------------------------------------|
| 1 | `ImageWidget`, loaded from `layout.cfg` | A hand-added image shows          |
| 2 | Drag and drop, copy and save           | Dropped image survives a restart   |

## Later (separate commits)

- GIF support. Godot has no built-in GIF loading, so this needs its own spec.
- Move, scale and delete with the mouse (edit mode).
