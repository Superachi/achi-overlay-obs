# Spec: UI Folder Layout

Status: done.

Group `frontend/ui/` by what the files are for. Moves only, no behaviour changes.

```
frontend/ui/
├─ MenuEntry.cs          shared by all of the below
├─ controls/             ActionButton, Dropdown, PopupList, Tooltip
├─ topbar/               TopBar, TopBarContent (new), WindowOrder
└─ theme/                theme.tres, icons/
```

| New file        | Holds                                                         |
|-----------------|---------------------------------------------------------------|
| `TopBarContent` | What is in the bar and loading its icons, moved from `Main.cs` |

## What has to change with the moves

| Reference                          | Where                           |
|------------------------------------|---------------------------------|
| Theme path                         | `project.godot`                 |
| Icon path                          | the icon loading code           |
| `source_file`                      | `.svg.import` files, then a re-import |
| Folder names in text               | `Styling.md`, `TopBar.md`       |

`.cs.uid` and `.import` files move together with their file, using `git mv`.

## Before and after

| When   | Do                                                              |
|--------|-----------------------------------------------------------------|
| Before | Close the Godot editor, so it does not write over the moves     |
| After  | Build, import, start the game; check bar, icons, theme, menus   |

One iteration, one commit.
