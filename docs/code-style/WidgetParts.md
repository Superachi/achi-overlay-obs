# Widget Parts

Reusable pieces a widget can hold. Check here before building one.

## Sprite sheets

Plays a PNG cut into cells, or a GIF, as an animation. Reference:
`SpriteTestWidget` in `frontend/widgets/test/`.

| Piece                | Job                                                              |
|----------------------|------------------------------------------------------------------|
| `SpriteSheet`        | The file name and settings; `Load` and `Save` under a key prefix |
| `SpriteSheetFrames`  | `Build` gives `SpriteFrames` and the frame size; caches the file |
| `SpriteSheetRows`    | The file row and the settings; each only shown for its file type |

All are in `frontend/widgets/sprites/`.

### Settings

| Setting             | For | Range           | Default     | Key              |
|---------------------|-----|-----------------|-------------|------------------|
| File                | Both | PNG or GIF     | None        | `sprite`         |
| Cell width / height | PNG | 1 px to image   | Whole image | `sprite_cell_*`  |
| Frames              | PNG | 0 = all cells   | 0           | `sprite_frames`  |
| Frames per second   | PNG | 1-60            | 8           | `sprite_fps`     |
| Speed               | GIF | 0.1-5           | 1           | `sprite_speed`   |

- Cells run left to right, then top to bottom.
- A cell size that doesn't divide the image: the remainder is ignored.

### Using it in a widget

| Step | Do                                                                                  |
|------|-------------------------------------------------------------------------------------|
| 1    | Hold a `SpriteSheet` (own key if there are several) and a `SpriteSheetFrames`       |
| 2    | `Load` and `Save` it in the widget's own `Load` and `Save`                          |
| 3    | Add `SpriteSheetRows.Create(label, sheet, set)` to the properties; `set` calls `actions.SetSetting` |
| 4    | Build an `AnimatedSprite2D` from `Build`; rebuild when the file or cutting changes  |
| 5    | Apply `Fps` and `Speed` without rebuilding, as `SpriteTestWidget._Process` does     |

`LayoutCleanup` keeps stored images named under `file` or `sprite`. A new key has to be
added there, or its image is removed as unused.
