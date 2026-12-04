# Spec: Rebuild Button

Status: done, with one OBS limitation (see Things to know).

A button in the overlay that closes the game, rebuilds it and starts it again.

```
button ──> confirm ──> start restart-game.ps1 ──> game quits
                              │ (own console window)
                              └─> wait for exit ──> import ──> build ──> start-game.ps1
```

| Piece                                  | Job                                                  |
|----------------------------------------|------------------------------------------------------|
| `scripts/run-game/restart-game.ps1`    | Waits for the old process, imports, builds, starts   |
| `OS.CreateProcess` (built into Godot)  | Starts the script so it outlives the game            |
| `start-game.ps1`, unchanged            | Starts the game, so `stop-game.ps1` still works      |
| Import (`godot --headless --import`)   | Picks up new assets, which a build alone does not    |

## Behaviour

| Case                      | Result                                                     |
|---------------------------|------------------------------------------------------------|
| Where the button is       | Top bar, right side, left of `↓`                           |
| Click                     | A [Modal](Modal.md) asks first: Cancel / Rebuild           |
| While rebuilding          | The overlay is gone; the console shows progress            |
| Build succeeds            | Game starts; the console shows its logs                    |
| Build fails               | The previous build is started (`-NoBuild`); errors stay in the console |
| Game was started by hand  | Works too, as the script is given the process ID           |
| Not on Windows            | No button                                                  |
| Script fails              | The console stays open until Enter                         |

## Things to know

- OBS loses the picture during the rebuild, and picks the window up again by itself.
- Limitation: with the Godot editor open, OBS seems to switch to the editor during the rebuild and stay there. Reselect the overlay in OBS by hand, or close the editor first.
- The OBS Window Capture source needs Capture Method `Windows 10 (1903 and up)`.
- Logs move to the new console, not the terminal or VS Code that started the game.

## Iterations

| # | Build                                  | Check                                          |
|---|----------------------------------------|------------------------------------------------|
| 1 | `restart-game.ps1`, run by hand        | Closed game comes back rebuilt; broken build falls back |
| 2 | Button with confirm modal              | One click restarts; OBS picks the window up    |

Needs the modal's bottom row (done).
