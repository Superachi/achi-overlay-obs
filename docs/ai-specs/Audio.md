# Spec: Audio (Sound Effects)

Status: proposal, to be agreed.

One place to play short sounds, built on Godot's audio system.
Takes the ideas of `Achi.Godot.Audio`, not the package itself.

## Shape

```
any code ──Sounds.Play(Sound)──> SoundPlayer (Node) ──> AudioStreamPlayer per Sound ──> "Sfx" bus ──> "Master" bus
                                                                                                      └ limiter
```

| Piece                     | Kind              | Job                                             |
|---------------------------|-------------------|-------------------------------------------------|
| `Sound`                   | Resource (`.tres`) | One sound's settings, edited in the inspector  |
| `SoundPlayer`             | Node              | Creates and reuses players; added by `Main`     |
| `default_bus_layout.tres` | Godot resource    | The buses, made in the editor's Audio panel     |

Code in `frontend/audio/`, sound files and `.tres` files in `assets/sounds/`.

## Sound

| Property    | Default | Meaning                                          |
|-------------|---------|--------------------------------------------------|
| `Stream`    | none    | A WAV, OGG, MP3 or `AudioStreamRandomizer`       |
| `Volume`    | 1.0     | Linear, 0 to 1                                   |
| `MaxVoices` | 4       | How many copies may overlap                      |

## Use

```csharp
SoundPlayer.Play(Sounds.Click);
SoundPlayer.StopAll();
```

`Sounds` lists every `Sound` in one file, so a wrong name fails the build, not at runtime.

## From the old library to Godot

| `Achi.Godot.Audio`            | Here                                    | Difference                          |
|-------------------------------|-----------------------------------------|-------------------------------------|
| `ConfigureBuses`              | `default_bus_layout.tres`               | No code                             |
| `PitchVariance`               | `AudioStreamRandomizer`                 | Also random volume and variants     |
| `MaxInstances`, tracking list | `max_polyphony`                         | At the limit the **oldest is cut off**; before, the new one was skipped |
| New player per sound, freed after | One kept player per `Sound`         | Nothing to clean up                 |
| Throws above -10 dB           | `AudioEffectHardLimiter` on `Master`    | Loud sounds are tamed, not refused  |
| `GlobalPosition` (2D)         | Dropped: plain `AudioStreamPlayer`      | No left/right panning               |
| `Wait`                        | Dropped                                 | Caller uses a timer                 |

`AudioStreamPolyphonic` (one player for everything) was considered: it needs our own bookkeeping for a limit per sound.

## Behaviour

| Case                          | Result                        |
|-------------------------------|-------------------------------|
| `Sound` without a stream      | Logged as error, nothing plays |
| Overlay minimized or behind   | Sound still plays             |
| Restart or close              | Sounds stop                   |

## Iterations

| #  | Build                                                  | Check                                            |
|----|--------------------------------------------------------|--------------------------------------------------|
| ➡️ 1 | `Sound`, `SoundPlayer`, one test sound, "Say hello" plays it | Heard on each click; rapid clicks overlap  |
| 2  | Bus layout with `Sfx` and limiter                      | OBS captures it; a loud sound doesn't clip       |
| 3  | Randomized variant of the test sound                   | Pitch differs per play                           |
| 4  | `[audio] volume` in `config.cfg`, applied to `Sfx`     | Value is kept after restart                      |

## Not included

- Music, looping, fades
- Positional audio
- Volume slider or mute button in the UI
- Dropping your own sound files onto the overlay

## Open questions

| Question                                   | Proposal                                      |
|--------------------------------------------|-----------------------------------------------|
| What will make sounds first?               | Unknown; it may change what is needed         |
| At the voice limit, cutting the oldest OK? | Yes                                           |
| Where does the test sound come from?       | You supply a short WAV or OGG                 |
| Static `Play`, or a Godot autoload?        | Static `Play`, like `Log`; `Main` stays in charge |
