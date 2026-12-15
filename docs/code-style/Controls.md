# Controls

The buttons and inputs that exist. Check here before specifying or building a
control: reuse one, or extend it. A new one is added to this list.

Controls are in `frontend/ui/controls/`, setting records in `frontend/edit/properties/`.

## Buttons

Never a plain Godot `Button`: ours animate and have our tooltips.

| Type           | For                              | Notes                                          |
|----------------|----------------------------------|------------------------------------------------|
| `ActionButton` | Doing one thing                  | Shrinks on click; `SetShown` appears and disappears; `Text` and `Icon` can change; `Disabled` greys it out |
| `ToggleButton` | On or off, radio buttons, tabs   | Pulses while on; one `ButtonGroup` allows only one |
| `Dropdown`     | A button that opens a menu       | Entries are `MenuEntry` children, at any depth |
| `PopupList`    | The menu itself                  | Used by `Dropdown`, the right-click widget menu and the right-click empty-space menu (add a widget) |
| `LinkedButton` | Opening and closing a linked window | Always has the window icon; in `frontend/edit/floating-panel/`, see [ConfigPanels.md](ConfigPanels.md#linked-windows) |

All are described by a `MenuEntry`: text, action, children, tooltip, icon, style.

`MenuEntry.Separator` in a `PopupList` draws a thin line with a little room around it, to group lines. It is compared by reference: use it as it is, never copy it with `with`.

| `Style`        | Look                                              |
|----------------|---------------------------------------------------|
| none           | Default                                           |
| `DangerButton` | Red on hover: takes the overlay off the stream    |
| `PopupListDangerRow` | The same for a menu line, such as `Delete`  |
| `PopupList.HeadingStyle` | A title line in a menu: dimmed, can't be chosen |

## Settings

A widget describes its settings as records; `PropertyRow` makes the control.
Changes go through the edit history (`WidgetActions`), so they can be undone.

| Record                          | Control       | For                          | Reset  |
|---------------------------------|---------------|------------------------------|--------|
| `NumberProperty`                | `NumberField` | A number; with `Preview`, a slider | Optional |
| `RangeProperty`                 | `RangeField`  | A lowest and highest number: two boxes and a `RangeSlider` | Yes |
| `TextProperty`                  | `TextField`   | One line of text             | No     |
| `TextProperty(Multiline: true)` | `TextArea`    | Several lines, resizable     | No     |
| `ToggleProperty`                | `ToggleField` | On or off                    | Yes    |
| `ChoiceProperty`                | `ChoiceField` | One of a few, all visible    | Yes    |
| `ColorProperty`                 | `ColorField`  | A solid colour               | Yes    |
| `FileProperty`                  | `FileField`   | A file, dropped or browsed for; optional `Play` | Yes |
| `SoundProperty`                 | `FileField`   | A sound: WAV or MP3, with `Play` | Yes |
| `ImageFileProperty`             | `FileField`   | An image: PNG, JPG, GIF, ICO or SVG | Yes |
| `FontFileProperty`              | `FileField`   | A font: TTF, OTF, WOFF or WOFF2, also picked from the installed ones (`SystemFontPicker`) | Yes |
| `ButtonProperty`                | `ActionButton` | An action, nothing to undo  | No     |

A setting that depends on another gets `{ Shown = () => ... }`: its row is only
there while that is true, in any menu.

`SoundRows.Create` gives every row of one sound, for a tab of its own, as the sound
button's `Audio` tab.

For a sound setting among others, use `SoundRow.Create` with a `SoundSettings`: it adds
`Configure`, which opens the sound's linked window. Save its file under the key `sound` in
`layout.cfg`, or add its key to `LayoutCleanup`: otherwise the sound is removed as unused.

### Images and fonts

Both records take a `StoredFile` (a Godot object holding `FileName`, so the edit history can
change it) and a `SetFile` that goes through `actions.SetSetting`. Draw with:

| Kind  | Stored in         | Drawn with                         |
|-------|-------------------|------------------------------------|
| Image | `user://images/` (`ImageContent.Folder`) | A texture input (`WidgetParts.md`), or `ImageContent.Create(path, out size)` |
| Font  | `user://fonts/`   | `Fonts.Get(fileName)` (null: default font) |

Cleanup removes stored files that no widget names. Save the file name under a key
`LayoutCleanup` knows, per folder:

| Folder   | Keys                       |
|----------|----------------------------|
| images   | `*_image`, `sprite`, `*_sprite` |
| sounds   | `sound`, `letter_sound`    |
| fonts    | `*_font`                   |

A key starting with `*` matches any key with that ending, so a widget's `banner_image`
needs no change. An unknown key means its file is removed.

A new image format is added to `ImageLoader` and `ImageContent.Extensions`; a new font
format to `Fonts.Extensions`. SVG is rasterised once at 1024 px on its longest side, unless a size is asked for (`IconView`).
`FilesTestWidget` (`Add widget` > `Test`) shows both settings in use.

A new kind needs a record, a control, and a line in `PropertyRow`. A control with
a reset button starts its row with `FieldStart.AddTo`.

## Other pieces

| Type           | For                                                        |
|----------------|------------------------------------------------------------|
| `Modal`        | A question or settings to deal with first; `Modal.Confirm` asks |
| `Notifications` | Tells the user something that needs no answer, as a pop-up and a list behind the bell. Never only in `Log`: that is for developers. See [Notifications.md](../Notifications.md) |
| `Tooltip`      | `Tooltip.Attach(control, text)`                            |
| `SmoothScroll` | A list that scrolls smoothly                               |
| `ResizeGrip`   | Dragging a corner to resize                                || `RangeSlider`  | A slider with two handles, looking like an `HSlider`       |
| `DropZone`     | A dashed area for dropped files; edges move in while `Hovered`   |
| `FileDrag`     | Which files are being dragged over the window (Windows)    |
| `DropPoint`    | Where files were dropped on the window                     |

Whatever is on or being typed in pulses in the accent colour, with `AccentPulse`.
Text inputs get this by themselves from `FocusGlow` (both in `frontend/ui/effects/`).

Floating panels with settings: see [ConfigPanels.md](ConfigPanels.md).

## Buttons as widgets

As `SoundButtonWidget`: an `ActionButton` in the widget's `Content`, with
`TakesMouse` true. In edit mode it is selected and moved, never pressed.
