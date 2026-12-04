# Spec: GIF Support

Status: both iterations done.

Drop a GIF onto the overlay and it plays, looping. Builds on [ImageWidget.md](ImageWidget.md).

## Decoding: a .NET library

Godot has no built-in GIF loading, so we use a NuGet package.

| Library                 | Licence                | Notes                                              |
|-------------------------|------------------------|----------------------------------------------------|
| **SkiaSharp** (chosen)    | MIT                  | `SKCodec` gives frames and timings; native binaries |
| ImageSharp              | Six Labors Split       | Pure C#; recent versions need a licence key at build time for direct references |

## Shape

```
file ──> SKCodec ──> frames + durations ──> SpriteFrames ──> AnimatedSprite2D
```

| Piece         | Job                                                          |
|---------------|--------------------------------------------------------------|
| `GifDecoder`  | SkiaSharp lives only here: file to full frames and durations |
| `GifSprite`   | Builds an `AnimatedSprite2D` from the decoded frames         |
| `ImageWidget` | Shows stills or GIFs; same widget type for both              |

Code in `frontend/gif/`.

## Playback: built into Godot

| Setting             | Value                                           |
|---------------------|-------------------------------------------------|
| One texture per frame | No sprite sheet needed                        |
| Animation speed     | 1 fps, so each frame duration is in seconds     |

`Achi.Godot.Art` is not used: the built-in node covers it with one dependency less.

## Behaviour

| Case                       | Result                         |
|----------------------------|--------------------------------|
| Looping                    | Forever                        |
| Frame delay under 20 ms    | 100 ms, as browsers do         |
| One-frame GIF              | Shown as a still image         |
| Broken or unsupported file | Warning logged, ignored        |
| Over 200 MB decoded        | Warning logged, ignored        |

Size, position, layer, copying and saving work as for PNG and JPG.

## Iterations

| # | Build                          | Check                                         |
|---|--------------------------------|-----------------------------------------------|
| 1 | Add SkiaSharp, `GifDecoder`    | Logs frame count and durations inside Godot   |
| 2 | `GifSprite`, playback, drop    | A dropped GIF animates and survives a restart |
