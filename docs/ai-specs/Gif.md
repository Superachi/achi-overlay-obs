# Spec: GIF Support

Status: iteration 1 of 3 done.

Drop a GIF onto the overlay and it plays, looping. Builds on [ImageWidget.md](ImageWidget.md).

## Decoding: a .NET library

Godot has no built-in GIF loading, so we use a NuGet package.

| Library                 | Licence                | Notes                                              |
|-------------------------|------------------------|----------------------------------------------------|
| **SkiaSharp** (chosen)    | MIT                  | `SKCodec` gives frames and timings; native binaries |
| ImageSharp              | Six Labors Split       | Pure C#; recent versions need a licence key at build time for direct references |

## Shape

```
file ──> SKCodec ──> frames + durations ──> sprite sheet ──> SpritePlayer (Achi.Godot.Art)
```

| Piece         | Job                                                              |
|---------------|------------------------------------------------------------------|
| `GifDecoder`  | SkiaSharp lives only here: file to full frames and durations     |
| `GifSheet`    | Packs the frames into one grid texture                           |
| `ImageWidget` | Plays GIFs with `SpritePlayer`; same widget type as still images |

Code in `frontend/gif/`.

## Playback: `Achi.Godot.Art`

| To resolve first | Detail |
|---|---|
| Multi-row sheets | `CalculateSpriteSheetCell` applies `%=` before computing the row, so playback never leaves row one. Fix in the library |
| How to reference | NuGet package from the local feed (suggested) or project reference |
| Dependencies     | Brings GodotSharp 4.5.1 (project is 4.6.2), GodotSharpEditor, Newtonsoft.Json; check an export |

## Behaviour

| Case                       | Result                         |
|----------------------------|--------------------------------|
| Looping                    | Forever                        |
| Frame delay under 20 ms    | 100 ms, as browsers do         |
| One-frame GIF              | Shown as a still image         |
| Broken or unsupported file | Warning logged, ignored        |
| Over 200 MB decoded, or sheet too large for a texture | Warning logged, ignored |

Size, position, layer, copying and saving work as for PNG and JPG.

## Iterations

| # | Build                                  | Check                                         |
|---|----------------------------------------|-----------------------------------------------|
| 1 | Add SkiaSharp, `GifDecoder`            | Logs frame count and durations **inside Godot** |
| 2 | Fix rows in the library, reference it  | Project builds; a two-row sheet plays fully   |
| 3 | `GifSheet`, playback, drop             | A dropped GIF animates and survives a restart |

Iteration 1 comes first because native binaries loading in Godot is the biggest unknown.
