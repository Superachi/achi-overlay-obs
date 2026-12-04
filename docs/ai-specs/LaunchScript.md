# Spec: Launch Script

Status: done.

`scripts/run-game/start-game.ps1` builds and runs the overlay, so you (or Claude) can launch it with one command. Follows [PowerShell.md](../code-style/PowerShell.md).

## Flow

```
dotnet build ──ok──> godot-mono.exe --path <repo> [options]
      └──fail──> stop, show errors
```

## Options

| Option             | Effect                         | Default                                |
|--------------------|--------------------------------|----------------------------------------|
| (none)             | Build, then run                |                                        |
| `-Detailed`        | Adds `--verbose`               | off                                    |
| `-DebugCollisions` | Adds `--debug-collisions`      | off                                    |
| `-NoBuild`         | Skips `dotnet build`           | off                                    |
| `-GodotPath`       | Godot executable to use        | `D:\Documents\Godot\GodotExe\godot-mono.exe` |
| `-Help`            | Prints usage                   |                                        |

`-Verbose` is reserved by PowerShell, hence `-Detailed`.

## Behaviour

| Case            | Result                                                   |
|-----------------|----------------------------------------------------------|
| Running         | Script stays attached; game output shows in the terminal |
| Build fails     | Godot is not started; non-zero exit code                 |
| Godot not found | Error naming the path tried                              |

## Stopping

`scripts/run-game/stop-game.ps1` closes only the instance `start-game.ps1` opened, never the editor or other Godot games.

```
start-game ──writes──> .godot/game.pid ──read by──> stop-game ──> close window ──5 s──> force kill
```

| Case                          | Result                                      |
|-------------------------------|---------------------------------------------|
| `.godot/game.pid` contents    | Process ID and start time                   |
| Game closes                   | `start-game.ps1` deletes the file and exits |
| No file, or process gone      | "Game not running", stale file removed      |
| ID reused (start time differs) | Nothing is closed                          |
| Started twice                 | Second start refuses while the first runs   |
| `-Help`                       | Prints usage                                |

## Not included

Breakpoint debugging: `launch.json` attaches the C# debugger, a script cannot.
