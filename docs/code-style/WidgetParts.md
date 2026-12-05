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

## Test widgets

| Rule | Detail |
|------|--------|
| Where | `frontend/widgets/test/`, under `Add widget` > `Test` |
| Purpose | Try a shared part before a real widget uses it; real widgets can start from it |
| Example | `SurfaceTestWidget`, type `test_surface` |
