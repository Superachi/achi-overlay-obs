# Widget Parts

Reusable pieces for widgets. Use them instead of making your own.

## Text style (`frontend/widgets/text/`)

One shared set of text settings: font, size, colour, transparency, bold, italic,
underline, strikethrough, outline (colour, thickness).

| Piece           | Job                                                                       |
|-----------------|---------------------------------------------------------------------------|
| `TextStyle`     | The settings. `Load`/`Save(file, section, prefix)`, `Apply(Control)`, `CreateFont()` |
| `TextStyleRows` | The rows for the config menu. `Create(style, set, prefix)`                |
| `StyledLabel`   | Shows plain text in a `TextStyle`; follows changes, also undo and redo    |
| `Fonts`         | Loads the stored font files (`user://fonts/`)                             |

### Using it in a widget

| Step | Do                                                                                   |
|------|--------------------------------------------------------------------------------------|
| 1    | Keep `public TextStyle Style { get; } = new(size)`                                   |
| 2    | Show the text with `new StyledLabel(Style) { Value = text }`                         |
| 3    | `Style.Load/Save(file, Name, "text")` in the widget's `Load` and `Save`              |
| 4    | `TextStyleRows.Create(Style, (property, value, scrolled) => actions.SetSetting(this, Style, property, value, scrolled))` in a `ConfigGroup` |
| 5    | Several styles: one `TextStyle` each, with its own key prefix and row prefix         |

Example: `TextTestWidget` (`frontend/widgets/test/`).

### Notes

| Topic       | Detail                                                                              |
|-------------|-------------------------------------------------------------------------------------|
| New option  | Add the property to `TextStyle` (also `Changeable`, `Signature`, `Load`, `Save`) and a row to `TextStyleRows` |
| Bold, italic| `ChatFont.Create(bold, italic, baseFont)`, a `FontVariation`                        |
| Text        | Added with `AddText`, never read as BBCode                                          |
| Fonts       | Copied by `FileStore.CopyIn`; unlike sounds, unused ones are not removed            |
| Transparency| Of the text only: a widget using a style sets `HasTransparency => false`            |
| Not yet     | The chat keeps its own `ChatStyle`                                                  |
