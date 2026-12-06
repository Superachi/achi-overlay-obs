# Logging

Draft: iteration 8 of [#40](https://github.com/Superachi/achi-overlay-obs/issues/40) completes it
with what to log where, and the log widget's controls.

Code is in `backend/logging/`. Safe to call from any thread.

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
| New category | Is on, and appears in the panel once its logger exists              |
| File      | `user://logs/overlay-YYYY-MM-DD.jsonl`, one JSON object per line in the shape of Seq's CLEF (`@t`, `@mt`, `@l`), the newest 7 kept |
| Added by the file | `Category`, `Session` (per start), `Version`, and scope properties |
