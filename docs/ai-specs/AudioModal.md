# Spec: Audio Modal

Status: all iterations done.

A modal for tweaking one sound, so audio settings don't crowd the properties menu.
Used by every sound setting. Builds on [Audio.md](Audio.md), [Modal.md](Modal.md)
and [ChatSound.md](ChatSound.md).
The sound button no longer uses it: see [SoundButtonTabs.md](SoundButtonTabs.md).
The chat's `Cooldown` is now a quiet time: see [issue 2](https://github.com/Superachi/achi-overlay-obs/issues/2).

## In the properties menu

The sound field stays as it is, with one more button:

```
┌┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┐
┆        [file]  pop.wav        ┆
└┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┘
[↻][ Play ][ Browse file ][ Configure ]
```

| Moves into the modal                        | Stays in the menu                    |
|---------------------------------------------|--------------------------------------|
| Volume sliders (button, enter, letter)      | `Cooldown`, `Every X letters`: they say *when* to play, not how it sounds |

## The modal

```
┌ Chat 1 - Letter sound                    [X] ┐
├──────────────────────────────────────────────┤
│ [ drop zone: file name ]                     │
│ [↻][      Play      ][    Browse file    ]   │
│ ──────────────────────────────────────────   │
│ Volume            ↻ [ 0.80 ]  ─────●─        │
│ Volume variation  ↻ [ 0.10 ]  ●──────        │
│ Pitch             ↻ [ 1.00 ]  ──●────        │
│ Pitch variation   ↻ [ 0.20 ]  ─●─────        │
│ Max at once       ↻ [    4 ]  ──●────        │
├──────────────────────────────────────────────┤
│              [ Cancel ]  [ Done ]            │
└──────────────────────────────────────────────┘
```

| Setting       | Default | Range      | Meaning                                  | Godot                  |
|---------------|---------|------------|------------------------------------------|------------------------|
| Volume        | 1.0     | 0 to 1     | Linear                                   | `VolumeLinear`         |
| Pitch         | 1.0     | 0.5 to 2   | Higher is also faster and shorter        | `PitchScale`           |
| Volume variation | 0    | 0 to 1     | Each play adds a random number from minus to plus this to `Volume` | Per voice, see below |
| Pitch variation  | 0    | 0 to 1     | The same for `Pitch`                     | Per voice, see below |
| Max at once   | 4       | 1 to 16    | Beyond it the oldest is cut off          | Our own limit          |

## Variation

Replaces the random switches and ranges: one slider each, with `Volume` and `Pitch`
always shown.

```
each play:  value = base + random(-variation .. +variation), kept within the base's limits
```

| Case                     | Result                                                     |
|--------------------------|------------------------------------------------------------|
| Variation 0 (default)    | Always the base value                                      |
| Pitch 1, variation 0.2   | Between 0.8 and 1.2                                        |
| Past a limit             | Held at it: volume 1 with variation 0.2 gives 0.8 to 1, with the top picked more often |
| Control                  | `NumberProperty` with slider                               |
| Saving                   | `..._volume_variation`, `..._pitch_variation`              |
| Older layout files       | Random ranges and switches are ignored: variation starts at 0 |

## Conditional rows (new, reusable)

Kept for later use: no setting needs it now. Any setting, in any menu, can say when
it is shown:

```csharp
new NumberProperty("Speed", ...) { Shown = () => settings.Animated }
```

| Piece            | Job                                                       |
|------------------|-----------------------------------------------------------|
| `WidgetProperty` | Gets an optional `Shown` condition; without one, always shown |
| `ConfigPage`     | Hides the row and its gap, following changes at once, undo included |
| Search           | Never brings back a row whose condition is false          |

It is added to [Controls.md](../code-style/Controls.md).

## Range setting

Kept for later use: no setting needs it now.

Godot has no slider with two handles, so this is a new control: `RangeProperty`,
shown by `RangeField`. It is added to [Controls.md](../code-style/Controls.md).

| Case                       | Result                                          |
|----------------------------|-------------------------------------------------|
| Two boxes                  | Lowest and highest, typed or scrolled as numbers |
| Two handles on one line    | Drag either; the part between is highlighted    |
| One passes the other       | It pushes the other along                       |
| Both equal                 | No randomness: always that number               |
| Reset                      | The value the setting gives                     |

## Playing

Each voice needs its own pitch and volume, so a sound plays through Godot's
`AudioStreamPolyphonic`: `PlayStream` takes both per voice. This replaces
`MaxPolyphony`: we stop the oldest voice ourselves at the limit.

## Behaviour

| Case                        | Result                                                   |
|-----------------------------|----------------------------------------------------------|
| Opening                     | `Configure`; also without a sound, to set one there      |
| Changes                     | Used at once, so `Play` lets you hear them               |
| `Play`                      | Disabled without a sound; ignores cooldown and every X   |
| `Done`, `X`, Escape         | Keeps the changes and closes                             |
| `Cancel`                    | Puts everything back as it was on opening, and closes    |
| Undo, redo                  | All changes of one visit are **one** step                |
| Nothing changed             | No undo step                                             |
| While open                  | As any modal: darkened, top bar hidden, `Ctrl+Z` off     |
| Dropping a file on the zone | Works in the modal; elsewhere ignored                    |
| Stream                      | Viewers see the modal and the darkening                  |
| Restart or close while open | Changes not yet closed are lost                          |
| Messages arriving           | Chat sounds play with the settings as they are now       |

The properties menu stays open behind the darkening.

## Saving

Each sound is one set of settings, saved together when the modal closes, under the
sound's key. The old volume keys keep working.

| Sound         | File key       | Other keys                                     |
|---------------|----------------|------------------------------------------------|
| Sound button  | `sound`        | `volume` (as now), `sound_pitch`, ...          |
| Chat enter    | `sound`        | `sound_volume`, `sound_pitch`, ...             |
| Chat letter   | `letter_sound` | `letter_sound_volume`, `letter_sound_pitch`, ... |

`...` is `_volume_variation`, `_pitch_variation` and `_max_voices`, each after the
sound's key.

## Code

| Piece           | Where                       | Job                                          |
|-----------------|-----------------------------|----------------------------------------------|
| `SoundSettings` | `frontend/audio/`           | One sound's file and settings; load and save |
| `SoundModal`    | `frontend/edit/sound/`      | The modal; its rows are a `ConfigPage`       |
| `SoundProperty` | existing                    | Takes a `SoundSettings`; adds `Configure`    |
| `RangeProperty`, `RangeField` | `edit/properties/`, `ui/controls/` | The range setting |
| `Modal`         | existing                    | Takes any content, not only a message        |
| `FileField`     | existing                    | Accepts drops inside a modal                 |
| `Sounds`        | existing                    | Plays a `SoundSettings`                      |
| `EditHistory`   | existing                    | Records a whole `SoundSettings` change as one |

## Sound bus

All sounds get their own audio bus, `Sounds`, so a global volume can be added later
without touching each sound.

```
all sounds ──> Sounds bus ──> Master ──> output device
```

| Piece        | Change                                                             |
|--------------|--------------------------------------------------------------------|
| Bus layout   | `default_bus_layout.tres`, Godot's own file, with the `Sounds` bus |
| `Sounds`     | The player and each `PlayStream` use that bus                      |

## Maintainability and reusability

| Kind     | What                                                                   |
|----------|------------------------------------------------------------------------|
| Reused   | `Modal`, `ConfigPage`, `FileField`, `ActionButton`, `NumberProperty`, `EditHistory` |
| Reusable | `SoundRow` and `SoundModal` for any new sound; `RangeField` for any range |
| Reusable | `Shown`, for any setting that depends on another |
| Change   | A new sound setting is one property in `SoundSettings` (listed in `Changeable`) and one row in `SoundModal` |

## Iterations

The audio system comes first: no UI for a setting until it can be played.

| #    | Build                                                        | Check                                       |
|------|--------------------------------------------------------------|---------------------------------------------|
| 1    | Audio system: `SoundSettings` with all settings, loaded and saved; `Sounds` plays them through `AudioStreamPolyphonic`. No new UI | Values set by hand in `layout.cfg` are heard: pitch, both ranges, max at once. Existing sounds and volumes behave as before |
| 2    | `Configure` opens the modal with the file field and `Volume`; volume sliders leave the menu | One `Ctrl+Z` undoes a whole visit; `Cancel` reverts; drop works |
| 3    | `Pitch` and `Max at once` in the modal                       | Heard with `Play`; survive a restart        |
| 4    | `RangeField`, `Random pitch` and `Random volume` in the modal | Handles and boxes agree; equal ends don't vary |
| 5    | Random on or off in `SoundSettings` and `Sounds`. No new UI | Set by hand in `layout.cfg`: on uses the range only, off the number only |
| 6    | `Shown` conditions; the two switches in the modal | Rows swap on switching and on undo; both values survive a restart |
| 7    | Variation sliders replace the random switches and ranges, in `SoundSettings`, `Sounds` and the modal | `Play` varies around the base; 0 doesn't vary; survives a restart |
| 8    | Dedicated `Sounds` bus                                       | Sounds are as loud as before; muting the bus silences them all |

## Not included

- Trimming, fades, effects, more audio buses
- Presets, or copying settings between sounds
- A global volume slider: later, on the `Sounds` bus
- Waveform view

## Open questions

| Question                                       | Suggestion                                      |
|------------------------------------------------|-------------------------------------------------|
| Keep `Play` and `Browse file` in the menu too? | Yes, quick to use without opening the modal     |
| Should `X` and Escape keep or revert?          | Keep, so only `Cancel` throws work away         |
