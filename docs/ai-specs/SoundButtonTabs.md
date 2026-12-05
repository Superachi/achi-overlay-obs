# Spec: Sound Button Tabs

Status: all iterations done.

The sound button's properties get two tabs, and its sound settings sit in the menu
itself instead of behind `Configure`. Builds on [AudioModal.md](AudioModal.md) and
[ConfigMenu.md](ConfigMenu.md).

## The menu

```
┌ Sound button 1 - Properties      [search] [X] ┐
│ [ Audio ] [ Widget ]                          │
├───────────────────────────────────────────────┤
│ Sound                                         │
│ [ drop zone: file name ]                      │
│ [↻][      Play      ][    Browse file    ]    │
│ Volume              ↻ [ 1.00 ]  ──────●       │
│ Volume variation    ↻ [ 0.00 ]  ●──────       │
│ Pitch               ↻ [ 1.00 ]  ──●────       │
│ Pitch variation     ↻ [ 0.00 ]  ●──────       │
│ Max at once         ↻ [    4 ]  ──●────       │
└───────────────────────────────────────────────┘
```

| Tab               | Settings                                       |
|-------------------|------------------------------------------------|
| `Audio` (first)   | The sound field and every setting of the modal |
| `Widget`          | `Name`, then the settings every widget has     |

## Behaviour

| Case               | Result                                                  |
|--------------------|---------------------------------------------------------|
| `Configure`        | Gone from the sound button                              |
| Undo, redo         | Each change is its own step, as other settings          |
| Size and search    | As every tabbed menu: fits its contents, with search            |
| Saving             | Unchanged: same keys in `layout.cfg`                    |
| Chat sounds        | Unchanged: they keep `Configure` and the modal          |

## Maintainability and reusability

| Kind     | What                                                                 |
|----------|----------------------------------------------------------------------|
| Reused   | `ConfigTab`, `ConfigGroup`, `SoundProperty`, `NumberProperty`        |
| Reusable | `SoundRows`: the rows of one sound, for a menu and for `SoundModal`; each says how a change is made |
| Kept     | `SoundModal` and `SoundRow`, for the chat and later features         |
| Change   | A new sound setting is added once, in `SoundRows`, and shows in both |

## Iterations

| #    | Build                                   | Check                                           |
|------|-----------------------------------------|-------------------------------------------------|
| 1    | `SoundRows`, used by `SoundModal`       | The chat's modal works as before                |
| 2    | The two tabs on the sound button        | Settings work, undo one by one, survive a restart; drop works |

## Open questions

| Question                              | Suggestion                                     |
|---------------------------------------|------------------------------------------------|
| Move the chat sounds into tabs too?   | No: five rows per sound would crowd its tabs   |
