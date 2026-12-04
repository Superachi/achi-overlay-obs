# Spec: Audio and Sound Button

Status: all iterations done.

A button widget that plays a sound file you drag into its config menu. It is the
first user of a small, shared way to play sounds. Builds on [Widget.md](Widget.md)
and [ConfigMenu.md](ConfigMenu.md); files are stored as in [ImageWidget.md](ImageWidget.md).

## Button widget

```
┌──────────────────┐        ┌──────────────────┐
│ 🔊  airhorn      │        │ 🔊  No sound     │
└──────────────────┘        └──────────────────┘
```

The icon is Font Awesome's `volume-high`, not an emoji.

| Topic          | Behaviour                                                |
|----------------|----------------------------------------------------------|
| Add            | `Add widget` > `Sound button`; type `sound_button`       |
| Label          | The `Name` setting; if empty, the sound's file name without extension |
| Size           | Fits the icon and label; `Scale` as for every widget     |
| Look           | The top bar's `ActionButton`: same style, shrinks on click |
| Click          | Plays the sound, only with edit mode off                 |
| In edit mode   | Selected and moved as any widget; never plays or animates |
| No sound set   | Shows `No sound`; a click does nothing                   |
| On stream      | Viewers see it, as every widget                          |

## Config menu

```
Name
[ airhorn                    ]
Sound
↻ [ drop zone, see below ]
Volume
↻ [ 1.00 ]  ──────●
```

| Setting | Default | Meaning                            |
|---------|---------|------------------------------------|
| Name    | empty   | The label                          |
| Sound   | none    | Set by dropping a file on the field |
| Volume  | 1.0     | Linear, 0 to 1                     |

`Play` plays the sound, so it can be tested without leaving edit mode.

## File field (new kind of setting)

`FileProperty` (label, accepted extensions, get, set, prompt), shown by `FileField`.

| Case                        | Result                                      |
|-----------------------------|---------------------------------------------|
| WAV or MP3 dropped on it    | Copied to `user://sounds/`, then set        |
| Other type, or unreadable   | Warning logged; the old sound stays         |
| Several files               | The first is used                           |
| Same name, same content     | The existing copy is used; nothing is copied |
| Same name, other content    | New copy gets a number; nothing is overwritten |
| Audio dropped elsewhere     | Warning logged, ignored                     |
| Any file dropped on the menu | Never becomes an image widget              |
| Reset                       | No sound                                    |
| Undo, redo                  | As other settings; the copies stay on disk  |

A file is set by dropping it or with `Browse file`, see below.

## Drop zone (replaces the box)

```
Sound
   ┌┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┐
   ┆    [upload/file]    ┆    upload and "Drag a sound here",
   ┆  Drag a sound here  ┆    or file and the file's name,
   └┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┄┘    in the outline's grey
   [↻][ 🔊 Play ][ Browse file ]    Play is disabled without a sound
```

`SoundProperty` is the whole setting (accepted types, import, `Play`), for any menu.

| Topic       | Choice                                                            |
|-------------|-------------------------------------------------------------------|
| Outline     | Dashed, drawn with `DrawDashedLine`: style boxes can't be dashed   |
| Drop        | Anywhere in the zone, as before                                   |
| Browse file | `ActionButton`; opens Godot's `FileDialog` as the Windows dialog, filtered to WAV and MP3 |
| Chosen file | Imported exactly as a dropped one                                 |
| Long name   | Wraps; the menu never widens                                      |
| Tooltip     | None: the instruction is in the zone                              |
| Hovering a WAV or MP3 | The zone's edges move in; outline, icon and text fade to the accent purple. Back on drop or leave. Other files: no change |
| Icons       | Font Awesome `upload` and `file`                                  |

### Seeing the drag (Windows only)

Godot only reports the drop. `FileDrag` (in `frontend/ui/drag-drop/`) registers its
own Windows drop target in front of Godot's and passes every call on to it.

## Storing files

`FileStore` is used for sounds and images, so images get the same reuse.

```
drop cat.png ──> cat.png taken? ──no──> copy as cat.png
                      │yes
                 same content (FileAccess.GetMd5)? ──yes──> use it
                      │no
                 try cat_2.png, cat_3.png, ... the same way
```

## Playing

```
SoundButtonWidget ──Sounds.Play(file, volume)──> AudioStreamPlayer per file ──> "Master" bus
```

| Topic            | Choice                                                      |
|------------------|-------------------------------------------------------------|
| Loading          | `AudioStreamWav.LoadFromFile`, `AudioStreamMP3.LoadFromFile` |
| Overlap          | `MaxPolyphony` 4; at the limit the oldest is cut off        |
| Overlay behind or minimized | Sound still plays                                |
| Restart or close | Sounds stop                                                 |
| File missing     | Warning logged; the button stays                            |

## In `layout.cfg`

```ini
[sound_button_1]
type="sound_button"
position=Vector2(30, 30)
name=""
sound="airhorn.mp3"
volume=1.0
```

## Cleanup

At start and end of a session, files in `user://sounds/` that no widget uses are
removed. This covers deleted buttons and replaced sounds.

| Rule                                        | Why                                           |
|---------------------------------------------|-----------------------------------------------|
| Never during a session                      | Undo history and other widgets may use a file |
| Skipped if `layout.cfg` is missing or unreadable (for that whole session), or can't be saved | Otherwise every sound would look unused |
| Runs even when no widget was deleted        | A replaced sound leaves no deleted widget     |

## Code

| Piece               | Where                        | Job                                  |
|---------------------|------------------------------|--------------------------------------|
| `SoundButtonWidget` | `frontend/widgets/`          | The button and its settings          |
| `Sounds`            | `frontend/audio/`            | Loads, keeps and plays; made by `Main` |
| `FileStore`         | `frontend/widgets/`          | `ImageStore` made general: copies into a given folder, reuses identical files |
| `FileProperty`      | `frontend/edit/properties/`  | The new setting                      |
| `FileField`         | `frontend/ui/controls/`      | Takes the drop (`Window.FilesDropped`) |
| `LayoutCleanup`     | existing                     | Also cleans `user://sounds/`         |

## Iterations

| #    | Build                                             | Check                                       |
|------|---------------------------------------------------|---------------------------------------------|
| 1    | `Sounds`, button widget, sound set by hand in `layout.cfg` | Click plays; rapid clicks overlap; edit mode doesn't play; OBS captures it |
| 2    | `Name`, `Volume` and `Play` in the config menu       | Changes, undo, survive a restart            |
| 3    | File field with drag and drop, `FileStore`        | A dropped WAV or MP3 plays after a restart; dropping the same sound or image again adds no copy |
| 4    | Cleanup of unused sounds                          | Replaced and deleted sounds are removed     |
| 5    | `docs/code-style/Controls.md` (see below)         | Every button and input type is listed       |
| 6    | Drop zone with `Browse file` and hover effect     | Drop and browse both import; the name shows; hovering squeezes; image drops still work |

## Controls documentation

The last iteration, so that it includes `FileField`. The aim: future specs and
code reuse what exists.

| In `Controls.md` | Content                                                      |
|------------------|--------------------------------------------------------------|
| Buttons          | Each type: what it is for, when to use it                    |
| Inputs           | Each field and its property, e.g. `TextField`, `TextProperty` |
| Rule             | Check this list before specifying or building a new control  |

The line in `CLAUDE.md` about checking the docs covers pointing specs to it.

## Later

- `Sfx` bus with a limiter, and a master volume
- Random pitch (`AudioStreamRandomizer`)
- A "Play sound" action in [Events.md](Events.md)
- OGG

## Not included

- Music, looping, fades, positional audio
- Stopping a playing sound

## Open questions

| Question                                  | Suggestion                          |
|-------------------------------------------|-------------------------------------|
| Events.md also has a `button` widget      | Later, merge: a click raises an event and the sound becomes optional |
