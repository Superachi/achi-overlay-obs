# Logging

Code is in `backend/logging/`, the widget in `frontend/widgets/log/`. Safe to call from any thread.
Spec: [#40](https://github.com/Superachi/achi-overlay-obs/issues/40).

## Writing a line

```csharp
private static readonly Logger _log = Log.For("Layout");
_log.Info("Saved slot {Slot} with {Count} widgets", name, count);
```

| Part      | Rule                                                              |
|-----------|-------------------------------------------------------------------|
| Logger    | One per class: `Log.For("Category")`, as a `private static readonly` field |
| Category  | A short name: `Layout`, `Twitch`, `Chat`, ...                     |
| Template  | A constant. Never interpolate values into it with `$"..."`        |
| Values    | Arguments, up to 3, matched to the `{Name}` holes by position     |
| Old style | `Log.Info("text")` still works: category `App`, no properties     |
| Call site | The compiler fills in file and line: never pass them yourself     |

## Levels

| Level   | Use                                                  |
|---------|------------------------------------------------------|
| Debug   | Detail for finding a bug. Off by default             |
| Info    | Normal events: connected, saved, loaded              |
| Warning | Something was skipped or fell back; the app continues |
| Error   | An operation failed; data may be affected            |

## What always gets logged

| Line            | Why                                                         |
|-----------------|-------------------------------------------------------------|
| Warning, Error  | Switches only affect Debug and Info                         |
| `Data` category | Operations that create, change or delete user data, and changes to the logging switches. Always written to the file |

## Property names

| Rule | Why |
|------|-----|
| Don't name a hole `Category`, `Session`, `Version` or `Operation` | The file adds those itself and replaces yours |
| Names are `PascalCase` words | They become fields in the file and in search |
| Values stay plain | A number or bool is kept; anything else is its text. No object is walked |

## What to log where

| Category | Logs |
|----------|------|
| `Config` | Loading and saving `config.cfg` |
| `Twitch`, `Chat` | Connection steps; chat as user and length (text only at Debug) |
| `Audio`, `Font`, `Image` | Files that loaded or were skipped, by file name |
| `Layout` | Saving, loading and cleaning up layouts |
| `Edit`, `Window` | Edit mode, undo history, panels and the top bar |
| `Data` | Anything that removes or changes user data, and the logging switches |

- Log events and failures, not every frame or every mouse move.
- A new area gets its own category.

## Never log

| What                                           | Instead                          |
|------------------------------------------------|----------------------------------|
| Twitch tokens, client secrets, device codes, or a URL that holds them | `Log.Secret(value)`: shows `***`, never stored |
| Full chat message text above Debug             | Username and length              |
| Absolute paths with the user's name            | `user://` paths                  |

## Scopes

`using (Log.Scope("Operation", id)) { ... }` adds the property to every line inside it, also across `await`.

## Switches and file

| Part      | Detail                                                                 |
|-----------|------------------------------------------------------------------------|
| Switches  | `Debug > Logging`: lowest level and one toggle per category. Kept in `[log]` of `config.cfg` |
| Dropped   | A line that is switched off is never built, so it costs almost nothing |
| New category | Is on. Add it to the list in `Log.cs` to have its switch in the panel from the start; otherwise it appears once its logger exists |
| File      | `user://logs/overlay-YYYY-MM-DD.jsonl`, one JSON object per line in the shape of Seq's CLEF (`@t`, `@mt`, `@l`), the newest 7 kept |
| Added by the file | `Category`, `Session` (per start), `Version`, and scope properties |

## Log widget

Shows the lines on the overlay. Outside edit mode the mouse scrolls, selects and copies.

| Control | Detail |
|---------|--------|
| Search | `Ctrl+F` with the mouse over it, or "Always show search bar". Plain words, plus `level:warn`, `category:twitch` or `Name:value` for a property |
| Held lines | While you scroll up or select, new lines wait and are added when you stop |
| Text tab | Font, size, transparency, outline, bold, italic, underline, strikethrough |
| Lines tab | Which parts show in front of the message, and the colour of each level |
| Limits | Keeps 1000 lines, shows the last 500 |

The Lines tab only changes the widget: the output, the file and the search keep every part.
