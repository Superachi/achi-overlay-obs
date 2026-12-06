# Layouts

Save the overlay's layout under a name, like an OBS scene.
Spec: [#39](https://github.com/Superachi/achi-overlay-obs/issues/39). Code is in `frontend/widgets/layout/`, the panel in `frontend/ui/topbar/LayoutsPanel.cs`.

## Idea

| Action          | Reads        | Writes                         |
|-----------------|--------------|--------------------------------|
| Change a widget | -            | Autosave                       |
| Save            | Autosave     | A slot (a confirm to overwrite) |
| Load            | A slot       | Autosave (the old one is backed up) |
| Rename, delete  | -            | That slot only                 |

Nothing is ever saved to a slot by itself. Save, load, rename, delete and restore are **edit mode only**: the `Layouts` button is hidden outside it, and the panel closes when edit mode ends.

## Files

```
user://layouts/
  autosave.cfg            layout, written on every change
  autosave.state.cfg      widget state (counts and so on)
  autosave.bak.cfg        the autosave from before the last load
  autosave.bak.state.cfg  its state
  <slot>.cfg              manual layout
  <slot>.state.cfg        manual widget state
```

- Images, sounds and fonts stay in their own folders: slots only name them.
- `LayoutCleanup` keeps every file that the autosave, the backup or any slot uses. If one of those can't be read, nothing is removed that run.
- A slot's name is its file name. No `\ / : * ? " < > |` or dots, at most 40 characters, not `autosave`. Compared without case.
- Only one backup is kept: loading twice in a row loses the original autosave.
- A `.cfg` copied into the folder by hand shows in the list the next time the panel opens.
- On first run, the old `user://layout.cfg` and `state.cfg` are moved in as the autosave.

## Code

| Part             | Role                                                              |
|------------------|-------------------------------------------------------------------|
| `LayoutFiles`    | Paths, and writing or copying a file through a temp file          |
| `LayoutSlots`    | List, save, rename, delete slots; moves the old autosave          |
| `LayoutSwitcher` | `Load(parent, slot)` and `RestoreBackup(parent)`: the one entry point for switching |
| `EditMode.LoadLayout` | Clears the selection, open menus and undo history around a switch |
| `LayoutsPanel`   | The top bar panel                                                 |

## Adding a transition

`LayoutSwitcher.Run` does *prepare* (read the slot; nothing changed yet), then *swap* (back up, copy files, replace the widgets). Wrap the swap in an animation there. Hotkeys or Twitch commands that switch scenes call `Load` too, but must check edit mode themselves if they should follow the same rule.

## Logging

| Event                        | Category, level   |
|------------------------------|-------------------|
| Slot saved, renamed, deleted; autosave moved or backed up; load started and finished; files removed by cleanup | `Data`, Info |
| Failed read, write or copy   | `Data`, Error     |
| Steps of a switch (`Step`, `Ms`) | `Layout`, Debug |

A save, rename, delete or load runs in an `Operation` scope: search the log for `operation:<id>` to see its lines.
