# CLAUDE.md

## Working style

- Work in small iterations that a human can follow.
- Spec first: write a spec in `docs/ai-specs/` and get it agreed before implementing.
- Every spec has a "Maintainability and reusability" section: what existing code it reuses, what new parts others can reuse, and how it stays easy to change.
- Before specifying or building anything, check `docs/` for specs and notes on existing features, and reuse them (e.g. buttons are `ActionButton`).
- In a spec's iterations table, mark the current iteration with ➡️ in the `#` column: the one being built or checked, or else the next one. Move it when an iteration is done; remove it when all are.
- Keep files small, ideally under 200 lines.

## Code style

- When writing code, check `docs/code-style/` for a relevant doc and follow it.

## Running the game

When asked to start or stop the game, use these scripts, not Godot directly.

| Action | Script                              | Note                                        |
|--------|-------------------------------------|---------------------------------------------|
| Start  | `.\scripts\run-game\start-game.ps1` | Builds first; stays attached, so run it in the background |
| Stop   | `.\scripts\run-game\stop-game.ps1`  | Only closes a game started by the script    |

If the game is already running, don't ask to restart it after a change: the user does that with the in-game rebuild and restart button.

## Art

- No AI art: never draw or generate icons, images or other art.
- Icons come from Font Awesome Free, in `frontend/ui/theme/icons/`.

## Godot

- Refer to the official Godot docs: https://docs.godotengine.org/en/stable/
- Prefer what is built into Godot or recommended by its docs over third-party solutions.

## Documentation

- Keep it concise.
- Favour tables and diagrams over paragraphs.
