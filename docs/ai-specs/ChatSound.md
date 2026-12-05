# Spec: Chat Sound

Status: all iterations done.

The cooldown described here is deprecated: a quiet time replaced it, see
[issue 2](https://github.com/Superachi/achi-overlay-obs/issues/2).

Sounds for the chat: when a message pops in, and for each letter the typewriter
types. Builds on [Audio.md](Audio.md) and [ChatCustomization.md](ChatCustomization.md).

## Where

No tab of its own: each sound sits with what it belongs to.

| Tab               | Group        | New settings, at the end of the group |
|-------------------|--------------|---------------------------------------|
| `Message card`    | `Enter`      | `Sound`, `Sound volume`, `Sound cooldown in seconds (0 is off)` |
| `Message content` | `Typewriter` | `Letter sound`, `Letter sound volume`, `Letter sound every X letters` |

| Setting  | Default | Range                                 | Control                       |
|----------|---------|---------------------------------------|-------------------------------|
| Sounds   | none    | WAV or MP3                            | `SoundProperty`               |
| Volumes  | 1.0     | 0 to 1                                | `NumberProperty`              |
| Cooldown | 0       | 0 to 300 s (5 minutes), whole seconds | `NumberProperty` with slider  |
| Every X letters | 1 | 1 to 20                             | `NumberProperty` with slider  |

## Enter sound

| Case                | Result                                                      |
|---------------------|-------------------------------------------------------------|
| A message pops in   | The sound plays                                             |
| During the cooldown | Silent; the sound is dropped, not queued                    |
| Cooldown starts     | When the sound plays; silent messages don't extend it       |

## Letter sound

| Case                        | Result                                              |
|-----------------------------|-----------------------------------------------------|
| A letter appears            | Plays for the 1st letter of a message, then every Xth: with 3, letters 1, 4, 7 |
| Space, or the sender's name | Silent                                              |
| Several letters in a frame  | Played once                                         |
| Fast typing                 | Up to 4 overlap; the oldest is cut off              |
| Several messages typing     | Only the newest is heard; older ones keep typing silently |
| Letters shown as made-up ones | Plays as each real letter appears                 |
| Typewriter off (speed 0)    | Silent                                              |
| Message leaves while typing | Stops                                               |

## Both

| Case                 | Result                                       |
|----------------------|----------------------------------------------|
| Test messages        | Play them, so they can be tried              |
| `Play` button        | Plays always, and leaves the cooldown alone  |
| Edit mode on         | Play: messages still pop in                  |
| Deleted chat         | Silent                                       |
| Several chat widgets | Each has its own settings and cooldown       |
| Same file for two settings | Each plays at its own volume           |
| Duplicate, undo, redo | As other settings                           |

## In `layout.cfg`

```ini
[chat]
sound="pop.wav"
sound_volume=1.0
sound_cooldown=0.0
letter_sound="tick.wav"
letter_sound_volume=1.0
letter_sound_every=1
```

Cleanup only keeps sounds under the key `sound`, so it has to learn `letter_sound`.

## Code

| Piece           | Change                                                     |
|-----------------|------------------------------------------------------------|
| `ChatSound`     | Both sounds, saving, cooldown                              |
| `ChatText`      | Reports newly typed letters                                |
| `ChatCardTab`, `ChatContentTab` | The rows; `ChatSoundTab` is removed        |
| `Sounds`        | A volume per play that doesn't change what is playing      |
| `LayoutCleanup` | Keeps `letter_sound` too                                   |

## Iterations

| #    | Build                                     | Check                                       |
|------|-------------------------------------------|---------------------------------------------|
| 1    | Move enter sound and volume to `Enter`; remove the tab | Plays for messages; survives a restart |
| 2    | Letter sound                              | Ticks with typing, not on spaces; survives a restart and cleanup |
| 3    | Cooldown                                  | With automatic test messages, once per cooldown |

## Not included

- Sounds for leaving, highlighted words, roles or particular users
- Several or random sounds, random pitch
