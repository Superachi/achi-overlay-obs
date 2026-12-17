# PNGTuber widget

A picture that reacts to your voice (type `pngtuber`, [spec #102](https://github.com/Superachi/achi-overlay-obs/issues/102)). Code: `frontend/widgets/pngtuber/`. Builds on the [microphone](code-style/WidgetParts.md) (#92).

## Flow

```mermaid
flowchart LR
  M[Microphone node] -->|RawDb every frame| V[VoiceLevel: attack and release]
  S[Settings: threshold, attack, release, full motion at] --> V
  V -->|speaking?| I[Idle or Speaking image]
  V -->|0 to 1 amount| X[VoiceMotion: hop, wiggle, squash]
  I -->|flip| T[AccentPlayer: transition motion]
  X --> C[Control around the images]
  T --> C
```

Controls nest so motions don't fight: `Content` > transition control (`AccentPlayer`) > voice control (`VoiceMotion`) > `FlipHolder` > the pictures. The widget itself is never animated.

## Settings

| Tab | Setting | Default | Meaning |
|---|---|---|---|
| Images | `Idle`, `Speaking` | none | Pictures (PNG, JPG, SVG, GIF, sprite sheet). A drop on the widget fills the first empty one, else replaces `Idle`. No `Speaking` picture: `Idle` stays |
| Voice | `Threshold` | -40 dB | Speaking starts here, stops 3 dB lower |
| Voice | `Attack`, `Release` | 40, 250 ms | How fast the level rises and falls |
| Voice | `Full motion at` | -12 dB | The level that gives motion its full strength |
| Motion | `Hop`, `Wiggle`, `Squash and stretch`, `Shake` | 0 (off) | Strengths, 0 to 3 |
| Motion | `Bounciness` | 0.5 | 0 lands flat, 1 bounces a few times |
| Motion | `Motion size` | Follows volume | Or `Fixed`: the same size at any volume while speaking |
| Motion | `Pivot` (+ X, Y in %) | Bottom middle | Where wiggle, squash, sway and transitions turn and scale. `Hop` and `Shake` ignore it |
| Motion | `Sway`, `Sway speed` | 0, 1 | A slow movement that runs all the time |
| Blink | `Blink`, `Eyes`, `Interval`, `Duration` | off, 2-6 s, 120 ms | `Eyes` is exactly 2 frames: open, then closed. Anything else: no eyes, a note in edit mode, one log warning |
| Transition | start and stop motion | None | The one-shot motions of `AccentStyle`, saved as `accent_start_*` and `accent_stop_*` |

Saved as `pngtuber_*`; the pictures as `pngtuber_idle_image`, `pngtuber_speaking_image` and `pngtuber_eyes_image` (keys must end in `_image`, or `LayoutCleanup` removes the files).

## Pieces

| Piece | Job |
|---|---|
| `VoiceLevel` (`backend/microphone/`) | dB and seconds in; smoothed level, `Speaking`, 0-1 `Amount` and a `Kicked` flag out. No nodes |
| `BounceSpring`, `BlinkTimer` (`backend/components/`) | A kicked, bouncing height (kicks stack); a random blink schedule that holds off during a transition |
| `VoiceMotion` | `Amount` to offset, rotation and scale of the voice control |
| `PngTuberStyle` | The voice, motion and blink settings |
| `PngTuberTabs` | The config menu |
| `MeterProperty`, `MeterField` | The live meter row, with a threshold line on `LevelMeter` |

## Reuse

`VoiceLevel` suits any widget that reacts to volume:

```csharp
level.ThresholdDb = -40; level.AttackMs = 40; level.ReleaseMs = 250; level.FullDb = -12;
level.Add(Microphone.Instance.RawDb, delta);   // every frame, after Microphone.Instance.Need()
if (level.Speaking) { /* level.Amount is 0 to 1 */ }
```

`PngTuberWidget.LevelSource` can be replaced to feed levels without a microphone (tests).

## Good to know

| Topic | Detail |
|---|---|
| Hidden widget | At rest, and the microphone is not asked for, so its icon goes away |
| Microphone trouble | `Idle` image, no voice motion; sway and blink carry on; a note in edit mode |
| Hop | A kick when speaking starts, or the level rises 6 dB after a dip. One rising sound kicks once |
| Hidden GIF | Both pictures stay loaded and only visibility flips, so a hidden GIF keeps playing |
