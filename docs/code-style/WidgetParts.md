# Widget Parts

Shared parts a widget can hold, instead of drawing or configuring things itself.

## Surface

A rectangle: filled or outline, rounded corners, see-through, two-stop gradient.

| Piece | Job |
|-------|-----|
| `SurfaceStyle` | The settings. `Load`/`Save(file, section, prefix)`; raises `Changed` |
| `Surface` | `ColorRect` that draws a `SurfaceStyle` with `surface.gdshader`; follows its size |
| `SurfaceRows` | The `WidgetProperty` rows for a style, with an optional label prefix |

Folder: `frontend/widgets/surface/`. A widget:

| Step | Do |
|------|----|
| 1 | Hold a `SurfaceStyle` in a field |
| 2 | In `_Ready`, add `new Surface(style)` to `Content`, full rect |
| 3 | Add `SurfaceRows.Create(this, actions, style)` to `Properties` |
| 4 | Call `style.Load/Save(file, Name, "prefix")` in `Load`/`Save`; use another prefix per surface |

| Good to know | Detail |
|--------------|--------|
| Units | Radius and outline width are in widget pixels, so scaling the widget scales them |
| Radius | Clamped to half the shortest side |
| Transparency | Its own number (the colour has no alpha); the end's 1 fades the box out |
| Modulate | The shader multiplies the incoming colour, so the widget's `Dim` and `Transparency` work |
| New effect | Add it to `SurfaceStyle`, the shader and `SurfaceRows` only |

## Text style (`frontend/widgets/text/`)

One shared set of text settings: font, size, colour, transparency, bold, italic,
underline, strikethrough, outline (colour, thickness).

| Piece           | Job                                                                       |
|-----------------|---------------------------------------------------------------------------|
| `TextStyle`     | The settings. `Load`/`Save(file, section, prefix)`, `Apply(Control)`, `CreateFont()` |
| `TextStyleRows` | The rows for the config menu. `Create(style, set, prefix)`                |
| `StyledLabel`   | Shows plain text in a `TextStyle`; follows changes, also undo and redo    |
| `Fonts`         | Loads font files (`frontend/widgets/`, shared with the font setting)      |

### Using it in a widget

| Step | Do                                                                                   |
|------|--------------------------------------------------------------------------------------|
| 1    | Keep `public TextStyle Style { get; } = new(size)`                                   |
| 2    | Make `new StyledLabel(Style) { Value = text }`; in `_Ready` add it to `Content`, full rect. Undo and redo of the text don't reach it: set `Value` in `_Process` when it differs |
| 3    | `Style.Load/Save(file, Name, "text")` in the widget's `Load` and `Save`              |
| 4    | `TextStyleRows.Create(Style, (property, value, scrolled) => actions.SetSetting(this, Style, property, value, scrolled))` in a `ConfigGroup` |
| 5    | Several styles: one `TextStyle` each, with its own key prefix and row prefix         |

Example: `TextTestWidget` (`frontend/widgets/test/`).

### Notes

| Topic       | Detail                                                                              |
|-------------|-------------------------------------------------------------------------------------|
| New option  | Add the property to `TextStyle` (also `Signature`, `Load`, `Save`) and a row to `TextStyleRows` |
| Bold, italic| `ChatFont.Create(bold, italic, baseFont)`, a `FontVariation`                        |
| Text        | Added with `AddText`, never read as BBCode                                          |
| Lines       | Underline and strikethrough are drawn by `TextLines`, not by Godot; they follow `HorizontalAlignment` |
| Fonts       | Saved as `prefix_font`, so unused copies are removed (see [Controls.md](Controls.md)) |
| Transparency| Of the text only: a widget using a style sets `HasTransparency => false`            |
| Not yet     | The chat keeps its own `ChatStyle`                                                  |

## Test widgets

| Rule | Detail |
|------|--------|
| Where | `frontend/widgets/test/`, under `Add widget` > `Test` |
| Purpose | Try a shared part before a real widget uses it; real widgets can start from it |
| Examples | `SurfaceTestWidget` (`test_surface`), `TextTestWidget` (`test_text`) |
