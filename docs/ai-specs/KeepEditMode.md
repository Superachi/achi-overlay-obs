# Spec: Keep Edit Mode Over a Restart

Status: done.

After `Restart` or `Rebuild` in the top bar, edit mode is on again if it was on. Builds on [Restart.md](Restart.md).

```
Restart / Rebuild ──edit mode on──> user:// marker file ──next start──> read, delete, switch edit mode on
```

## Behaviour

| Case                                        | Edit mode at the next start |
|---------------------------------------------|-----------------------------|
| `Restart` or `Rebuild` with edit mode on    | On                          |
| `Restart` or `Rebuild` with edit mode off   | Off                         |
| Closed, or stopped by script, then started  | Off, so a stream never starts with outlines by accident |
| Rebuild fails, previous build is started    | On                          |

On means as if the toggle was clicked: the button is lit, `Add widget` shows and the top bar stays.

## Changes

| Where           | Change                                                       |
|-----------------|--------------------------------------------------------------|
| New small class | Writes the marker; reads and deletes it at start             |
| `TopBarContent` | Writes it on restart; can start with the toggle on           |
| `ToggleButton`  | Can be switched on from code                                 |

The marker is a one-time note, not a setting, so it stays out of `config.cfg`.

## Iterations

| #    | Build          | Check                                                    |
|------|----------------|----------------------------------------------------------|
| 1    | All of the above | On after `Restart` and `Rebuild`; off after close and start |

## Not included

- Keeping the selection, the Properties panel or the undo history

## Open questions

| Question                              | Proposal                    |
|---------------------------------------|-----------------------------|
| Also keep it after closing the game?  | No, only `Restart`/`Rebuild` |
