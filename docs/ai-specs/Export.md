# Spec: Export

Status: done.

A script that exports the overlay for Windows, so it runs without the Godot editor.

## Output

```
build/
  AchiOverlayOBS.exe                    Godot + game data (about 100 MB)
  data_AchiOverlayOBS_windows_x86_64/   .NET runtime + C# code (about 190 MB)
```

The exe needs the data folder next to it: share or move both together.

## Iterations

| #  | Iteration                                                      | Check                                  |
|----|----------------------------------------------------------------|----------------------------------------|
| 1  | `export_presets.cfg` and `scripts/export/export-game.ps1`      | Script makes a `build/` that starts    |
| 2  | Restart works in an exported game, without Rebuild             | Export: Restart closes and comes back  |

## Choices

| Topic         | Choice                                                            |
|---------------|-------------------------------------------------------------------|
| Platform      | Windows x86_64, release                                           |
| Game data     | Embedded in the exe (`embed_pck`)                                 |
| Left out      | `docs/`, `scripts/`                                               |
| `build/`      | In `.gitignore`; the script adds `.gdignore` so Godot skips it    |
| Script        | Follows [PowerShell.md](../code-style/PowerShell.md), has `-GodotPath` and `-Help` |
| Settings      | Export and editor run share `user://` (same layout and config)    |
| Restart       | Export uses Godot's `OS.SetRestartOnExit`, no script              |

## Restart

| In an exported game (`OS.HasFeature("template")`) | Editor-built game |
|---------------------------------------------------|-------------------|
| Cancel, Restart                                   | Unchanged: Cancel, Restart, Rebuild |
| No "Last build" or rebuild text                   | Unchanged         |
| Edit mode is kept, as now                         | Unchanged         |

The ps1 script lives in the project folder, which an export lacks, and there is nothing to rebuild.

## Needs

Export templates matching the editor (4.6.2 mono).

## Not included

Installer, code signing, custom exe icon, other platforms.
