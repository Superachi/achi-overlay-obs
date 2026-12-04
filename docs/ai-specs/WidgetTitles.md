# Spec: Widget Titles

Status: iterations 1 and 2 done, 3 to be built.

Show a widget's id, such as `chat_1`, as a readable title: `Chat 1`.
A selected widget also shows it in a tag.

## Shape

One static function, in `frontend/widgets/WidgetTitle.cs`:

```csharp
WidgetTitle.Of(widget.Name)   // "chat_1" -> "Chat 1"
```

It returns text rather than being a `Label` of its own, so it also works in log lines and menu texts.

Only what is shown changes. The id stays as it is in `Name` and `layout.cfg`.

## Rules

`_` becomes a space, and the first letter a capital.

| Id          | Title      |                                     |
|-------------|------------|-------------------------------------|
| `chat_1`    | Chat 1     |                                     |
| `chat`      | Chat       | The first-run chat has no number    |
| `image_12`  | Image 12   |                                     |
| `my_big_log` | My big log | A hand-written section in the file |

Godot's `String.Capitalize()` is not used: it capitalizes every word, and also splits names such as `myChat`.

## Where

| Place                              | Now                       | Becomes                   |
|------------------------------------|---------------------------|---------------------------|
| Properties panel header            | `chat_1`                  | Chat 1                    |
| Selection tag (`SelectionBox`)     | none                      | Chat 1                    |
| Log: selection (`EditMode`)        | `selected chat_1`         | `selected Chat 1`         |
| Log: undo and redo (`EditHistory`) | `undo: Move chat_1`       | `undo: Move Chat 1`       |
| Log: errors and warnings about the layout file or an image | `[chat_1]` | Unchanged: it points to the section in the file |

## Selection tag

A purple rectangle (`Palette.Accent`, as the outline) with the title in white, shown while a widget is selected.

```
┌────────┐
│ Chat 1 │
■────────┴──────────■───────────────────┐
│                                       │
```

| Case                          | Result                                      |
|-------------------------------|---------------------------------------------|
| Normal                        | Above the outline, left edges lined up      |
| No room above on the screen   | Inside the outline, at its top left         |
| Widget partly off the left    | Tag stays on the screen                     |
| Widget is scaled              | Tag keeps its own size                      |
| Clicks on the tag             | Go through to what is behind it             |
| On stream                     | Shows, as the outline does                  |

The look is a `SelectionTag` entry in `theme.tres`, coloured by `Palette`.

## Iterations

| #    | Build                                    | Check                                   |
|------|------------------------------------------|-----------------------------------------|
| 1    | `WidgetTitle`, used by the panel header  | Header reads "Chat 1", "Image 2"        |
| 2    | Selection tag                            | Follows move, scale and resize; stays readable at screen edges |
| ➡️ 3 | Used by the selection, undo and redo logs | Log widget shows the titles            |

## Open questions

| Question                        | Proposal                        |
|---------------------------------|---------------------------------|
| Titles in the log lines too?    | Yes (iteration 3)               |
| "My big log" or "My Big Log"?   | Only the first letter a capital |
