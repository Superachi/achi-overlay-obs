# Spec: Chat Text Outline

Status: built.

A black outline around names and/or message text, so they stay readable over gameplay.
Extends [ChatCustomization.md](ChatCustomization.md).

## Settings

On the `Message content` tab, at the end of the `Name font` and `Message font` groups,
set separately.

| Setting           | Control          | Values  | Default |
|-------------------|------------------|---------|---------|
| Outline           | On/off           | On, off | Off     |
| Outline thickness | Number, slider   | 1 to 16 | 6       |

| Topic      | Behaviour                                                          |
|------------|--------------------------------------------------------------------|
| Colour     | Always black                                                       |
| Thickness  | Godot's `outline_size`; kept while the outline is off              |
| Changes    | Cards on screen update too, also while dragging the slider         |
| Settings   | Per widget, saved in `layout.cfg`, duplicated, undone and reset as the others |
| Highlights | Outlined as the rest of the message                                |
| Role icon  | No outline                                                         |

## How

Godot's font outline theme properties, `outline_size` and `font_outline_color`.

| Where                 | Outline set with                                  |
|-----------------------|---------------------------------------------------|
| Name above            | Theme overrides on the `Label`                    |
| Message               | Theme overrides on the `RichTextLabel`            |
| Name beside           | `PushOutlineSize` and `PushOutlineColor` around the name, so it is set apart from the message |

`RichTextLabel` clips its contents, which would cut the outline off at its edges, so
`ChatText` turns `ClipContents` off.

## Text effects

In the game:

| Effect        | With an outline                                                 |
|---------------|-----------------------------------------------------------------|
| Typewriter    | Letters not yet typed have no outline either                    |
| Decoding      | The outline follows the made-up letter                          |
| Bobbing       | The outline hops with its letter                                |
| Enter, leave  | Fades with the card; may show through half-faded letters        |

## Structure

| Piece            | Job                                                           |
|------------------|---------------------------------------------------------------|
| `ChatOutline`    | New: on/off and thickness of one outline; load and save       |
| `ChatStyle`      | Holds `NameOutline` and `TextOutline`                         |
| `ChatCard`       | Shows them                                                    |
| `ChatText`       | Outlines a name beside the text; no clipping                  |
| `ChatContentTab` | The rows                                                      |

## Iterations

| #    | Build | Check |
|------|-------|-------|
| 1    | Settings, rows and both outlines | Each alone and both; name above and beside; saved, duplicated, undone, reset |
| 2    | Text effects, fix what is off    | Typewriter, decoding, bobbing, highlights, enter and leave; edges not cut off |

## Not included

- Other outline colours
- Shadows
