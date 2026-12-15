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
| `Data` category | Operations that create, change or delete user data, and changes to the logging switches. Its Info lines pass whatever the switches say, so log them at Info, not Debug |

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
| `Notify` | Notifications shown (title only), removed or cleared, pop-ups switched on or off, a failed action button |
| `Microphone` | Microphone picked, opened, closed, not found, can't open, no signal (by device name; once per problem). Never audio or levels |
| `WindowTitle` | Windows picked, lost and found, by program name. Titles are private: only their length |

- Log events and failures, not every frame or every mouse move.
- A new area gets its own category.

## Never log

| What                                           | Instead                          |
|------------------------------------------------|----------------------------------|
| Twitch tokens, client secrets, device codes, or a URL that holds them | `Log.Secret(value)`: shows `***`, never stored |
| Full chat message text above Debug             | Username and length              |
| Titles of other programs' windows, at any level | The program's name, or the length |
| A viewer's message inside an event (cheer, resub) | Info: `DescribeWithoutMessage()`, with the length. Debug: the full `Describe()`. Do the same for any new event type that carries chat |
| Absolute paths with the user's name            | `user://` paths                  |

## Changing the logging code

| Rule | Why |
|------|-----|
| `Log` holds its lock while it writes to the file. Code it calls (`LogFile`, `Log.Added` handlers' own state) never calls `Log.For` or logs from inside that lock | A logger made there waits for the lock it is already in. `LogFile` makes its loggers in `Start` for this reason |
| Handlers of `Log.Added` run on the logging thread. Hand work to the main thread (`CallDeferred`), as `LogWidget` does | Lines come from network threads |
| A listener that also reads `Log.Recent` subscribes first, then reads, and skips lines it got twice | A line logged in between would be lost or shown twice |
| A listener subscribes in `_EnterTree` and unsubscribes in `_ExitTree` | The pair stays balanced if the node moves |
| `LogFile` keeps one open writer per day and gives up after 5 failed writes in a row | A locked file shouldn't stop the trail, and a dead disk shouldn't cost time per line |
| Show a line in the widget as one paragraph (line breaks become spaces) | The cap on shown lines counts paragraphs |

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
| Held lines | While text is selected, new lines wait and are added when you let go |
| Text tab | Font, size, transparency, outline, bold, italic, underline, strikethrough |
| Lines tab | Which parts show in front of the message, and the colour of each level |
| Limits | Keeps 1000 lines, shows the last 500 |

The Lines tab only changes the widget: the output, the file and the search keep every part.
