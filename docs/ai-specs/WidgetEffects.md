# Spec: Widget Effects

Status: all iterations done.

Transparency and dim for all widgets, and blur for images, in their `Properties` panel.
Builds on [ImageWidget.md](ImageWidget.md), [Gif.md](Gif.md) and [EditMode2.md](EditMode2.md).

```
┌ image_1 ─────────────────────── [X] ┐
│ ↻ Scale         [ 1.00 ]  ──●────── │
│ ↻ Transparency  [ 0.00 ]  ●──────── │
│ ↻ Dim           [ 0.00 ]  ●──────── │
│ ↻ Blur          [    0 ]  ●──────── │  images only
└─────────────────────────────────────┘
```

## Settings

0 always means unchanged, which is also the default and what reset gives.

| Setting      | Widgets | Range   | Step | At the maximum   | Saved as       |
|--------------|---------|---------|------|------------------|----------------|
| Transparency | All     | 0 to 1  | 0.01 | Invisible        | `transparency` |
| Dim          | All     | 0 to 1  | 0.01 | Pure black shape | `dim`          |
| Blur         | Images  | 0 to 64 | 1    | Very soft        | `blur`         |

## Behaviour

| Case                      | Result                                                      |
|---------------------------|-------------------------------------------------------------|
| Slider, typing, wheel     | As scale: live preview, one undo step per drag or scroll    |
| Restart, `Duplicate`      | Values are kept                                             |
| Missing from `layout.cfg` | 0                                                           |
| Out of range in the file  | Clamped                                                     |
| Dim                       | Darkens the colour only; see-through parts stay see-through |
| Transparency 1            | Still selectable in edit mode, by its selection box         |
| Fade in and out           | Still works, on top of the transparency                     |
| Blur unit                 | Pixels of the original file, so it looks alike at any scale |
| Blur at the border        | Stays inside the widget; the outer edge stays sharp         |
| Blur next to see-through  | Softens into it, without dark fringes                       |
| GIF                       | All three apply to every frame                              |

## Transparency and dim: `Modulate`

Godot's `CanvasItem.Modulate`, set on the widget itself, applies to all its children.

| Setting      | On the widget's `Modulate`     |
|--------------|--------------------------------|
| Transparency | Alpha = 1 - transparency       |
| Dim          | Red, green, blue = 1 - dim     |

| Piece           | Job                                                         |
|-----------------|-------------------------------------------------------------|
| `OverlayWidget` | Properties, `Modulate`, load and save                       |
| `WidgetActions` | The rows, in `DefaultProperties`                            |
| `EditHistory`   | One method for any number on a widget, with scroll merging  |
| `FieldStart`    | Reset button and label of every row, so the boxes line up   |

- The fade animates `Content.Modulate`, one level down, so the two multiply.
- A shader that sets `COLOR` must multiply the incoming `COLOR` in, or it ignores `Modulate`.

## Blur

Images only: chat and log would first have to be rendered to one picture.
Godot has no built-in blur for a single 2D node, so it is our own shader,
on the `TextureRect` or `AnimatedSprite2D`. Code in `ImageBlur`.

| Approach                                 | Quality            | Cost                   |
|------------------------------------------|--------------------|------------------------|
| **Mipmaps plus a few samples** (chosen)  | Smooth enough      | Same at any strength   |
| Mipmaps only (`textureLod`)              | Blocky when strong | Cheapest               |
| Gaussian over every pixel in the radius  | Best               | Grows fast with radius |
| Two-pass Gaussian through `SubViewport`s | Best               | More nodes per image   |

| Topic   | Choice                                                                |
|---------|-----------------------------------------------------------------------|
| Mipmaps | `Image.GenerateMipmaps`, for stills and GIF frames; a third more memory    |
| Fringes | Samples weighted by alpha; see-through pixels take nearby colours     |
| Blur 0  | The original pixels, as sharp as now                                  |

## Iterations

| #    | Build                                          | Check                                                |
|------|------------------------------------------------|------------------------------------------------------|
| 1    | `Transparency` on all widgets: row, history, save | Every kind; slider, undo, restart, duplicate, fade |
| 2    | `Dim`                                          | 1 gives a black shape; see-through parts stay        |
| 3    | `Blur`, with mipmaps                           | Smooth at 64; PNG edges and GIFs look right          |

## For later

| Item              | Note                                                              |
|-------------------|-------------------------------------------------------------------|
| Colour modulation | Tint through `Modulate`'s colour; needs a new colour picker control |
