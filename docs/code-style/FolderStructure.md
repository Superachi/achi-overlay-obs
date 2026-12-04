# Folder Structure

Where files go, and when a folder is split.

## Top level

| Folder       | Holds                                   |
|--------------|-----------------------------------------|
| `backend/`   | Logic without UI: config, logging, chat |
| `frontend/`  | Everything that is shown or edited      |
| `scripts/`   | PowerShell scripts                      |
| `docs/`      | Specs and code style                    |
| root         | Project files and the main scene only   |

`backend/` does not use anything from `frontend/`.

## Grouping

| Rule              | Detail                                                         |
|-------------------|----------------------------------------------------------------|
| Group by purpose  | By feature (`chat/`, `topbar/`), not by kind (`interfaces/`)   |
| When to split     | A folder has more than 20 source files                         |
| Group size        | At least 3 files; no folder for one or two                     |
| What stays behind | Files shared by several groups stay in the parent              |
| Depth             | At most 4 folders, e.g. `frontend/widgets/chat/menu/`          |
| No catch-alls     | No `misc/`, `utils/` or `helpers/`                             |

A folder over 20 files may stay whole if no clear groups exist.

## Splitting a long file

When a file is split because of its line count, prefer putting the parts in a new
folder, named after what they do together, even if the parent is under 20 files.

| Parts, with their close helpers | Do                          |
|---------------------------------|-----------------------------|
| 3 or more                       | Move them into a new folder |
| 1 or 2                          | Keep them next to each other |

```
feature/
├── Feature.cs      entry point and shared files
├── part-a/         3 or more files with one purpose
└── part-b/
```

## Names

| What       | Rule                                  | Example               |
|------------|---------------------------------------|-----------------------|
| Folders    | lowercase, words joined with `-`      | `twitch-integration/` |
| C# files   | PascalCase, same as the class         | `ChatWidget.cs`       |
| Shaders    | snake_case                            | `image_blur.gdshader` |
| Assets     | kebab-case                            | `trash-can.svg`       |

A file keeps its name when moved, so the folder does not replace a prefix:
`chat/menu/ChatTabs.cs`, not `chat/menu/Tabs.cs`.

## Assets

A shader, icon or scene lives next to the code that uses it. Shared ones live in
`frontend/ui/` (`theme/`, `effects/`).

## Moving files

| Step | Do                                                                      |
|------|-------------------------------------------------------------------------|
| 1    | Close the Godot editor                                                  |
| 2    | `git mv`, together with the `.uid` or `.import` file                    |
| 3    | Update `res://` paths in `.cs`, `.tscn`, `.tres` and `project.godot`    |
| 4    | Update `source_file` in moved `.import` files, then re-import           |
| 5    | Update paths and links in `docs/` and `CLAUDE.md`                       |
| 6    | Build, start the game and check what was moved                          |

Commit moves separately from code changes, so git keeps the history readable.
