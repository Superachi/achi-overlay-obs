# Widget Parts

Shared parts a widget can hold, instead of drawing or configuring things itself.

## Hidden and deleted widgets

| Rule | Detail |
|------|--------|
| Drawing | `OverlayWidget` hides `Content` while deleted or hidden in the widget list; draw inside it |
| Sound | Check `IsDrawn` before playing anything by itself |
| Layout | Controls in an undrawn `Content` aren't laid out: don't act on their sizes |

## Widgets as big as their content

Set the size with `FitTo(size)`, not `Size`: it keeps the widget on the screen, and brings it back when it grows again (`overlay-widget/OverlayWidget.Fit.cs`). Examples: clock, icon + label.

## Locked widgets

| Rule | Detail |
|------|--------|
| Widget kinds | `IsLocked` changes only edit mode, not drawing or use |
| Menu | `WidgetActions.MenuFor` replaces a locked widget's `Menu`, so entries a class adds are left out |
| Drop zones | A widget with a `NineSlicePlaceholder` sets `TakesDrops = !IsLocked \|\| IsSelected` |
| Picking | Anything new that picks a widget by the mouse (box select, `Ctrl`+click) skips `IsLocked` ones |

## Widget state

What happens while the overlay is used goes in the autosave's state file (`user://layouts/autosave.state.cfg`, see [Layouts](../Layouts.md)), apart from the settings.

| | Setting | State |
|-|---------|-------|
| Is | What you configure | What happened |
| Examples | Colour, a goal's target | A goal's count, ticked quests |
| File | `autosave.cfg` | `autosave.state.cfg` |
| Override | `Load` / `Save` | `LoadState` / `SaveState` |
| Written | By the edit history | When you call `SaveToState()` |
| Undo | Yes | No, also when changed in properties |
| `Duplicate` | Copied | Starts fresh |

| Step | Do |
|------|----|
| 1 | Override `SaveState(file)`: write under section `Name` |
| 2 | Override `LoadState(file)`: keep the current value for a missing key. It runs after `Load`, before `_Ready` |
| 3 | Call `SaveToState()` after every change |

| Rule | Detail |
|------|--------|
| File | Only `WidgetState` (`frontend/widgets/`) reads and writes it |
| Unreadable | Widgets start fresh, with a warning; the file is not overwritten, and cleanup waits |
| Writing | To a `.tmp` file, then renamed over the file |
| Cleanup | `LayoutCleanup` removes the state of widgets that are gone |
| Stored files | `LayoutCleanup` doesn't look here: don't name images, sounds or fonts in state |

Example: `StateTestWidget` (`test_state`).

## Which widgets to copy from

| Part | Real widgets using it |
|---|---|
| Text style | Clock, chat, icon + label |
| Chat messages (`ChatFeed`, `ChatCard`, `ChatSound`, `ChatTester`; `ChatMessage.UserId`, `AvatarCache`) | `ChatWidget`, `DialogueWidget` (see [Dialogue](../Dialogue.md)). `IChatListener` gets a widget the chat |
| One at a time, from a queue | `DialogueWidget` (`DialogueQueue`) |
| Icon and text | `IconLabelWidget` |
| Other programs' window titles | `WindowTitleWidget` |
| Letter animations | Clock and window title (whole text), chat (names and highlighted words) |
| Enter and exit motion | Chat cards and the dialogue box (`ChatCardMotion`), window title (a new title, through `MotionSwap`) |
| Rectangle (surface) | `StylizedRectangleWidget`; clock box, chat cards and chat panel, randomizer box (via `RectangleWindow`) |
| Texture input | The rectangle's texture and mask |

## Icon and text (`frontend/widgets/icon-label/`)

An image next to text, for anything that wants the pair (issue #16).

| Piece | Job |
|---|---|
| `IconView` | A stored image at a chosen longest side; no image, no size. A GIF animates |
| `IconText` | An `IconView` and a `StyledLabel`: `Side`, `Spacing`, `ShowIcon`, `Text`. Its minimum size fits both. Given a `TextAnimation`, the letters move |
| `IconLabelWidget` | The widget (type `icon_label`): settings, and a size that follows the content |

| Good to know | Detail |
|---|---|
| Size | After a change, call `Refresh()` before reading `GetCombinedMinimumSize()` in the same frame |
| Sharp SVG | Give `IconView.ShownScale` the scale it ends up at; it is rasterised in powers of two, 64 to 2048 px |
| Saving | Save the file name under a `*_image` key |

## Window titles (`backend/window-titles/`)

Reading the titles of other programs' windows (issue #81). Windows only.

| Piece | Job |
|---|---|
| `WindowTitles` | `List()`: visible windows with a title. `TryRead(window)`: its title now, false once closed |
| `WindowMatch` | A program's window, when only its name is known |
| `TitleFilter` | Removes phrases, one per line, from a title |
| `WindowFollower` | Reads one window about every second, and finds the program again. Never switches to a window that was open next to the lost one |
| `WindowPicker` | The list of windows, as the content of a linked window |

The last two are in `frontend/widgets/window-title/`.

| Good to know | Detail |
|---|---|
| Private | A title is never saved or logged. Keep it out of settings, so it can't reach the layout file or edit history |
| Cost | `List()` usually takes under a millisecond, a few when new windows appear; a follower calls it once per read, to know the program's other windows |
| Closed | A hidden or minimised window still exists. `List()` leaves hidden ones out |

## Microphone (issue #92)

The overlay's one microphone: loudness only, never played, recorded, saved or sent. Widgets ask for the level, so it is open only while one is drawn.

| Piece | Job |
|---|---|
| `AudioLevel` (`backend/microphone/`) | Samples in, RMS and peak in dBFS out (-60 to 0). No nodes or logging |
| `Microphone` (`frontend/audio/`; also `MicrophoneStatus`, `MicrophoneDevices`) | Node added by `Main`. `Need()` every frame the level is wanted; `LevelDb`, `PeakDb`, `Status`, `Device` |
| `MicrophoneConfig` | `[microphone] device` in `config.cfg`, saved by `ConfigLoader.SaveMicrophone` |
| `MicrophonePanel` | Top bar button: the device list, one choice for the overlay |
| `LevelMeter` | Control drawing the bar, peak marker, an optional `ThresholdDb` line and dB or message |
| `VoiceLevel` (`backend/microphone/`) | `RawDb` in, smoothed level, `Speaking` and a 0-1 `Amount` out (attack, release, threshold). See [PNGTuber](../PngTuber.md) |
| `MicrophoneMessages` | The text for a status that gives no level, for any widget |
| `MeterProperty` | A live meter as a settings row (`MeterField`); asks for the microphone only while shown and `Active` |
| `LevelGraph` | Control plotting the last ~10 s; `Configure(interval)`, `Add(db)`, `Smooth` draws a curve. `AudioLevel.RawDb` is the unsmoothed level, `LevelDb` the smoothed one |

| Step | Do |
|---|---|
| 1 | In `_Process`, if `IsDrawn`, call `Microphone.Instance.Need()` |
| 2 | Read `LevelDb`, `PeakDb`, `Status` |

Examples: `MicrophoneTestWidget` (`test_microphone`) and `PngTuberWidget` (`pngtuber`, [docs](../PngTuber.md)).

| Good to know | Detail |
|---|---|
| Direct read | `AudioServer.set_input_device_active` + `get_input_frames`, no bus. Godot marks these experimental |
| Closing | Closes about 0.5 s after the last `Need()`, so Windows' microphone icon goes away |
| Trouble | Not found or can't open: retried every 3 s, logged once. Never switches to another microphone by itself |
| Known limits | More than 2 channels doesn't work; of identical names the first is used; a Bluetooth headset may sound worse while open; picking may open the default for a moment |
| No signal | Only exact digital silence for 3 s. A noise gate or mute button causes it too |

## Changing saved settings

When a widget moves to a shared part and its keys in the layout file differ:

| Step | Do |
|---|---|
| 1 | Prefer a key prefix that matches the old keys, so they carry over by themselves |
| 2 | Else convert after the part's `Load`, only while the new key is missing |
| 3 | Erase the old keys in `Save`, or they are converted again over newer settings |

Examples: `OldChatMotion`, `OldChatText` (`frontend/widgets/chat/`).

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
| Many surfaces | Several can share a style, as chat cards do; each follows it only while in the tree |
| In a `PanelContainer` | Give the panel an empty stylebox and put the margins in a `MarginContainer`, so the surface fills the box: see `ChatCard` |
| New effect | Add it to `SurfaceStyle`, the shader and `SurfaceRows` only |

### Texture input (issues #13, #46)

An image and everything about how it is drawn. Give a `Surface` a `TextureStyle` (`surface.Picture = style`) and it fills the box with the image instead of a colour. Folder: `frontend/widgets/surface/texture/`.

Add a texture input to a widget:

| Step | Do |
|---|---|
| 1 | Hold a `TextureStyle` |
| 2 | In `_Ready`, add `new Surface(new SurfaceStyle()) { Picture = style }` to `Content`, full rect; for flips hold it in a `FlipHolder` |
| 3 | List `TextureWindow.Create(this, actions, style, "Image", tooltip)` in a group: the image row and a button for its settings window |
| 4 | `style.Load/Save(file, Name, "prefix")` |

| Settings | Detail |
|---|---|
| Look | Filtering, blur, rotation (quarter turns), flips: as if the file were turned, then flipped |
| Animation | GIF speed, or a PNG cut into cells (see Sprite sheets) |
| 9-slice | On: fills the box as a 9-slice, and Placement is hidden (see 9-slice) |
| Placement | Fit (Stretch/Fill), tiling per axis, scale, offset, scroll speed and direction |

| Piece | Job |
|---|---|
| `TextureStyle` | The settings, with `Sheet` (`SpriteSheet`) and `Slice` (`NineSliceStyle`); raises `Changed`. Keys: `{prefix}_image` and `{prefix}_image_*` (animation), `{prefix}_slice_*`, `{prefix}_*` |
| `TextureWindow` | The input: a `Use …` switch (`TextureStyle.Enabled`), the image row and a linked window. Off draws nothing and keeps the file and settings |
| `TextureMeasure` | Keeps the sizes the rows' limits follow while the window is open, also with nothing drawing the image |
| `TextureRows` | The rows; `SetFile` changes the image and resets the cutting, as one undo step |
| `TextureLayout` | Where one picture sits in the box and how big (`Place`), and the wrap length of scrolling (`Period`) |
| `TextureSource` | Loads frames, one texture each, shared per file and cutting, and counted (`Load`/`Release`) |
| `PictureLayer` | One image of a surface: its frames, playback, scroll and shader inputs |
| `texture_layer.gdshaderinc` | How the shader reads a layer: turning, tiling, 9-slice, blur |
| `Surface.Picture`, `Surface.Mask` | The two layers |
| `Surface.InStep` | For many surfaces showing one animated image (chat cards): all on the same frame, else each starts at the first |
| `TintRows` | The gradient mask and tint over a picture (the surface style's) |

A new texture setting goes in `TextureStyle`, `TextureRows` and the shader (through `PictureLayer`).

The offset (`OffsetX/Y`, in pixels of the image itself) has limits that follow the loaded image: `TextureStyle.ImageSize` is set by the `PictureLayer`, and the rows use `NumberProperty.CurrentMin/CurrentMax`.

A **mask image** (`surface.Mask = style`, widget prefix `mask`) cuts the box into the shape of another image: it shows where the image is opaque, or where it is see-through with `Invert`. It tiles and scrolls on its own, works with or without a `Picture`, and combines with the gradient mask (both multiply).

| Good to know | Detail |
|---|---|
| Mask and tint | The surface style's gradient colours multiply into the image: white unless `Tint`, see-through only while `Gradient` (the mask) is on. They don't scroll |
| Corners | `SurfaceRows.Create(..., part: SurfacePart.Corners)` |
| Tiling | The sampler repeats; `textureGrad` keeps the seams away. An axis that doesn't tile draws the image once, and shows nothing outside it |
| Flip | The widget holds the `Surface` in a `FlipHolder`, so image, masks and corners mirror together; the placeholder stays outside it |
| Filtering | Each layer has two samplers (`filter_linear_mipmap`, `filter_nearest`) set to the same texture; `_sharp` picks one |
| Blur | `texture_blur.gdshaderinc`. A radius in pixels of the picture, from the smaller mipmaps (`ImageTextures.CreateTexture`), always read smoothly. Samples stay inside the picture unless it tiles; a 9-slice is blurred as the box shows it, so it has no seams |
| No image | `Surface.PictureMissing`; the widget shows the `NineSlicePlaceholder` in edit mode |

### Rectangle: a background for any widget (issue #43)

A `RectangleStyle` is a `SurfaceStyle` plus a texture and a mask image: a plain colour or an image, with corners, outline, gradient, tint, tiling and scrolling.

| Piece | Job |
|---|---|
| `RectangleStyle` | `Fill` (Colour or Texture), `Colours` (colour mode and the corners), `Tint` (colours over an image), `Picture`, `Mask`. `Load`/`Save(file, section, prefix)`; raises `Changed` |
| `Surface(RectangleStyle)` | Draws it, and swaps the picture in and out with `Fill` |
| `RectangleRows.Tabs` | The tabs Fill, Mask image, Look. `extras` go first in Look, such as a widget's transparency |
| `RectangleWindow.Create` | A `LinkedProperty`: a button that opens those tabs in a linked window |

Give a widget a background:

| Step | Do |
|---|---|
| 1 | Hold `new RectangleStyle(new SurfaceStyle { ... })` (its look when new, also what reset gives; build a fresh one as `defaults`) |
| 2 | Add `new Surface(style)` to `Content`, full rect |
| 3 | List `RectangleWindow.Create(this, actions, style, "Box", tooltip, defaults)` in a group, or `RectangleRows.Tabs(...)` for a widget that is only a rectangle |
| 4 | `style.Load/Save(file, Name, "prefix")`. Keys: `{prefix}_*` (colours, as `SurfaceStyle`), `{prefix}_fill`, `{prefix}_tint_*`, `{prefix}_texture_*`, `{prefix}_mask_*` |

| Good to know | Detail |
|---|---|
| Each mode keeps its values | Colour mode uses `Colours`, texture mode `Tint`; the corners are `Colours` in both |
| Outline | Colour mode only: it follows the box, not the image |
| Shared textures | Cards of one chat share a loaded texture; each scrolls by itself |
| Flip | A widget that flips holds the `Surface` in a `FlipHolder`, as `StylizedRectangleWidget` does |

### The Image widget (issue #38)

There is no image widget class: `Add widget` > `Image` and a dropped file give a `StylizedRectangleWidget` set up for a picture.

| Piece | Detail |
|---|---|
| Preset | `ImagePresetId` in `LayoutLoader`: `Fill` = `Texture`, `Fit` = `Stretch`; ids `image_N`; saved as `stylized_rectangle` |
| Drop on a waiting one | `IImageDropTarget`: only the topmost widget at the drop point, while textured with no picture it can read |
| Box size | The first picture of an empty box sets it, as one undo step with the picture. Swapping keeps it |
| Drop elsewhere | `ImageDropHandler` makes a new one (`ShowPicture`) |

## Padding (`frontend/widgets/`)

Room between a box's edges and its content, for any widget (the chat's message cards use it).

| Step | How |
|---|---|
| Hold | `public PaddingStyle Padding { get; } = new();`, with `Load`/`Save(file, section, prefix)` |
| Rows | `PaddingRows.Create(widget, actions, Padding)`: one value, or one per side |
| Apply | `Sides` gives left, top, right, bottom, such as for a `MarginContainer`'s `margin_*` overrides |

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
| 6    | Copy one onto another: `actions.SetSettings(this, target, source.Values())`, one undo step |

`CenteredText` is a `StyledLabel` kept in the middle of its box.

Example: `TextTestWidget` (`frontend/widgets/test/`).

### Notes

| Topic       | Detail                                                                              |
|-------------|-------------------------------------------------------------------------------------|
| New option  | Add the property to `TextStyle` (also `Signature`, `Values`, `Load`, `Save`) and a row to `TextStyleRows` |
| Bold, italic| `ChatFont.Create(bold, italic, baseFont)`, a `FontVariation`                        |
| Text        | Added with `AddText`, never read as BBCode                                          |
| Lines       | Underline and strikethrough are drawn by `TextLines`, not by Godot; they follow `HorizontalAlignment` |
| Fonts       | Saved as `prefix_font`, so unused copies are removed (see [Controls.md](Controls.md)) |
| Transparency| Of the text only: a widget using a style sets `HasTransparency => false`            |
| Rows' limits | `TextStyleRowOptions`: largest size, no size slider, no underline and strikethrough, reset values, colour tooltip |
| One label, two styles | Fade each part's colours with `Faded`, not the control's `Modulate`: see `ChatCard` |

## Enter and exit motion (`frontend/widgets/motion/`)

One shared way for something to come and go: fade, grow or bulge, slide, with a
duration and an optional sound.

| Piece          | Job                                                                 |
|----------------|---------------------------------------------------------------------|
| `Motion`       | Settings of one direction; `Load`/`Save(file, section)`             |
| `MotionPlayer` | Plays a `Motion` on a `Control`; `Finished` signal; can turn around |
| `MotionRows`   | The settings rows for a config tab, undoable                        |
| `MotionSwap`   | Changes a shown value: the old leaves, then the new comes in        |

### Changing a value with motions

| Step | Do |
|------|----|
| 1 | `new MotionSwap(Enter, Exit, startValue, show)`: `show` puts a value in the content |
| 2 | Add it to `Content`, full rect, and the content in it, full rect |
| 3 | Every frame: `swap.Set(value, animated)`; pass false to show it at once, such as while not drawn |
| 4 | `swap.Replay()` for a preview button |

Example: `WindowTitleWidget`.

### Using it

| Step | Do                                                                                   |
|------|--------------------------------------------------------------------------------------|
| 1    | Keep `Motion Enter = new("enter")` and `Motion Exit = new("exit")`; load and save them |
| 2    | Add a `MotionPlayer(control)` to the tree; set `Rest` if the control isn't at (0, 0) |
| 3    | `player.Play(Enter, true)` to come in, `player.Play(Exit, false)` to leave           |
| 4    | `player.Snap(true/false)` to jump to shown or gone                                   |
| 5    | Put `MotionRows.Create(widget, actions, motion, "Slide from")` in a `ConfigTab`      |

| Also | Detail |
|------|--------|
| Own timing | `player.Play(motion, entering, seconds)` |
| No sound rows | `MotionRows.Create(..., withSound: false)` |
| No effect set | `motion.HasEffect` is false: `Snap` instead, or a leaving control lingers |

| Rule  | Detail                                                                        |
|-------|-------------------------------------------------------------------------------|
| Target | Animate `Content` or a child, never the widget: its position and scale are saved |
| Containers | Don't animate one that grows with its content: move a plain `Control` around it, or its size sticks |
| Sounds | Saved as `enter_sound`, `exit_sound`: `LayoutCleanup` keeps any `*_sound` key   |
| Turn around | Playing the other way mid-motion continues from where it is              |
| Unlike motions | Turning around jumps if the two differ: `LeaveFromHere(exit)` leaves from the current look instead, as chat cards do |

### One short movement (`AccentStyle`)

A movement of a whole control, played once now and then: `Hop`, `Bulge`, `Wobble`, `Wiggle`, `Shake`, `Squash`. Unlike a `Motion` it ends where it started.

| Piece | Job |
|---|---|
| `AccentStyle` | Effect, strength, duration; `Load`/`Save(file, section)` under `accent_*`, or `new AccentStyle("accent_start")` for another prefix when a widget has several |
| `AccentPlayer(target, style)` | `Play(pivot)` once, `Stop()` back at rest. The target rests at (0, 0), unscaled and unturned: a plain control around the content, not the widget |
| `AccentRows` | The effect, strength and duration rows |

Example: `DialogueBox`. A new effect goes in `AccentEffect`, `AccentPlayer._Process` and its constants.

### Curves for other things

`Curves` (`frontend/ui/animation/`) is the math alone, to animate something that
isn't a whole control, such as a number or a drawn shape.

| Function      | Gives                                                  |
|---------------|--------------------------------------------------------|
| `Interpolate` | A value between two, with Godot's easing equations     |
| `EaseInOrOut` | 0 to 1: fast then slow coming in, the reverse going out |
| `Bulge`       | A scale that overshoots 1 coming in, swells going out  |

### Adding an effect

| Step | Do                                                                    |
|------|-----------------------------------------------------------------------|
| 1    | A property in `Motion`, with its `Load` and `Save`                    |
| 2    | A row in `MotionRows`, with a tooltip                                 |
| 3    | A few lines in `MotionPlayer.Apply`                                   |

### Not replaced

| Kind          | Stays                                           |
|---------------|-------------------------------------------------|
| `Transition`  | UI                                              |

### Try it

Edit mode, `Add widget` > `Test` > `Motion test`, then `Properties`.

## Typewriter (`frontend/widgets/typewriter/`)

Types a `RichTextLabel` out letter by letter, with made-up letters for the ones to come and a hop per letter.

| Piece | Job |
|---|---|
| `TypewriterStyle` | Speed, untyped letters, bobbing and the letter sound; `Load`/`Save(file, section)`, `PlayForLetters` |
| `Typewriter` | The typing of one label. `Push`/`Pop` around the text, `Advance` every frame, `IsTyped` |
| `TypewriterRows` | The `Typewriter` and `Bobbing` groups for a config tab |
| `DecodeEffect`, `BobEffect` | The letter effects it uses |

| Step | Do |
|---|---|
| 1 | Hold a `TypewriterStyle`; load and save it |
| 2 | On a `RichTextLabel` with `VisibleCharactersBehavior = CharsAfterShaping`, make a `Typewriter(label, style, lettersTyped)` |
| 3 | `Push(text)`, `AddText(text)`, `Pop()`; call `Advance(delta)` in `_Process` |
| 4 | Play the sound from `lettersTyped`, only while `IsDrawn` |

Settings count from the next `Typewriter`. Reference: `ChatText`.

## Looping letter animations (`text-animation/`)

| Piece                | Job                                                              |
|----------------------|------------------------------------------------------------------|
| `TextAnimation`      | Settings of all effects, each with its own switch; load and save |
| `LetterEffect`       | Base of an effect: own `Age`, adds to `Offset` / `Transform`     |
| `HopEffect` etc.     | One effect each: hop, wiggle, bulge, shake, wobble, colour shift |
| `StyledLabel`        | The text style label; given a `TextAnimation`, it animates       |
| `TextAnimationRows`  | The config rows, for any widget                                  |

Use it in a widget:

1. Keep a `TextAnimation`; call its `Load` and `Save` from the widget's.
2. Show text with `new StyledLabel(style, animation) { Value = text }` (see Text style).
3. Add `TextAnimationRows.Create(widget, actions, animation)` to a config tab, or list
   `TextAnimationWindow.Create(...)` among settings: a button opening them in a linked window.
4. Several animations: give each a prefix in `Load` and `Save`.

Try it: `Add widget` > `Test` > `Letter animation test` (`frontend/widgets/test/`).

To animate only parts of a text, use a `LetterEffectSet` on your own `RichTextLabel`:
`Push` and `Pop` around each part, and set `Age` every frame. Use a set per font size.
Example: `ChatText` and `ChatName`.

To animate only now and then, such as a winner:

| On the `StyledLabel` | Does |
|----------------------|------|
| `Animate = false`    | Holds the effects off; the settings and font stay |
| `RestartAnimation()` | Starts the effects over, from the first letter |

A widget that starts differently passes `defaults:` (a `TextAnimation`, or a `SurfaceStyle` for `SurfaceRows`), so reset gives its own start.

### Add an effect

| Step | Do                                                                                                                  |
|------|---------------------------------------------------------------------------------------------------------------------|
| 1    | `TextAnimation`: a switch and numbers, with defaults, `Load` and `Save`                                             |
| 2    | A `LetterEffect` subclass: `Apply` returns early when off, else adds to `Offset`, calls `Transform` or sets `Color` |
| 3    | `LetterEffectSet`: add it to `_effects`                                                                       |
| 4    | `TextAnimationRows`: a `ConfigGroup`, with tooltips                                                                 |

Rules:

- Add to `Offset` and `Transform`, never replace: effects combine.
- Godot (4.6) ignores a `Color` set in the outline pass (`CharFXTransform.Outline`): effects can't colour outlines.
- To ease towards a position instead of setting it, use `LetterEffect.Follow` (soft follow); its rate is a setting, 0 for off.
- Time comes from `Age`, which the label owns, so new text doesn't restart effects.
- Keep `ClipContents` off on the label, or hops are cut off.
- Underline and strikethrough don't move with the letters.
- Animated labels use an MSDF font (`SmoothFont`), or turning and scaling letters jitter.
- MSDF shows holes or streaks with some fonts (overlapping shapes): the `Smooth letters` switch turns it off.
- Emoji still jitter: MSDF can't draw colour glyphs. Accepted.

## Word randomizers (`randomizer/`)

Two widgets: `Word flash randomizer` (type `randomizer`) and `Word reel randomizer` (type `reel_randomizer`).

| Piece                   | Job                                                                  |
|-------------------------|----------------------------------------------------------------------|
| `RandomizerWidget`      | Base: words, box, click, picking the winner, highlight, sounds, state |
| `FlashRandomizerWidget` | The base with `FlipStyle`, plus the word motions                     |
| `ReelRandomizerWidget`  | The base with `ReelStyle`, plus `Words shown` and `Direction`        |
| `RandomizerPool`        | Which words are still in, and the last winner (state)                |
| `SpinStyle`             | Base of how a spin looks                                             |
| `FlipStyle`             | One word at a time, slowing down                                     |
| `ReelStyle`             | Several words rolling past, fainter towards the edges                |
| `MovingText`            | A centred text that enters and leaves with a `Motion`                |

### Add a randomizer

| Step | Do                                                                                     |
|------|----------------------------------------------------------------------------------------|
| 1    | A `SpinStyle` subclass with its own nodes, filling its box                             |
| 2    | `Start`: prepare a spin through `words` that ends on `winner` after `duration` seconds |
| 3    | `Advance`: move it on; return true once settled                                        |
| 4    | Call `ShowedWord(number, reveal)` per word, `reveal` for the winner                   |
| 5    | `Lingers`: true while it still shows something around the winner after settling        |
| 6    | A `RandomizerWidget` subclass: `TypeId` (returned by `Type`) and `CreateSpin`          |
| 7    | Add it to `LayoutLoader` and the `Word randomizer` submenu in `AddWidgetEntries`       |

A subclass can also override:

| Member             | For                                            |
|--------------------|------------------------------------------------|
| `PrepareSpin`      | Style settings set as a spin starts            |
| `UpdateSpin`       | Style settings followed every frame            |
| `SpinRows`         | Extra rows of the spin on the Words tab        |
| `MotionToggles`, `WordMotionGroups` | Extra parts of the Motion tab |
| `Load`, `Save`     | Its own settings (call base)                   |

The widget picks the winner, so every style has the same odds. The style must end on it, in the middle of its box; once `Advance` returns true, the widget shows the winner there in its own look. A style that lingers hides its own copy of the winner.

## Word rotator (`frontend/widgets/rotator/`)

Shows some words of a list and slides it on one word at a time, round to the top (issue #97). Type `word_rotator`, under `Add widget` > `Interactive`.

| Piece | Job |
|---|---|
| `WordStrip` | Words in slots along one axis, slid by a fractional position; wraps round; fades words moving in or out. A list that fits the slots is shown once, centred. Reusable for any sliding list |
| `RotatorWidget` | Settings, pause timer, slide, clicks, box, text style, tick sound. Layout keys `rot_*` |

| Good to know | Detail |
|---|---|
| Clicks | Left: a word on; right: a word back. Edit mode's catcher covers the widget, so only outside edit mode (and while it is paused) |
| Position | A target moved by 1 per step; the slide eases to it. A step mid-slide carries on from the speed it has (`RotatorWidget.Slide.cs`), so fast clicks stay smooth. Not saved |
| `WordStrip` and the reel | `ReelStyle` has its own placement (winner, fixed word array); not shared yet |

## Every X (`frontend/audio/Every.cs`)

`Every.Reached(from, to, every)`: whether a run of things (letters, words) passed one that gets a sound.

## 9-slice (`frontend/widgets/nine-slice/`)

An image drawn as a 9-slice: corners keep their shape, edges and middle stretch or tile. Still, PNG sprite sheet or GIF; can be scaled up (issue #30).

9-slicing is a mode of the texture input (`TextureStyle.Sliced`, see "Texture input"), so any texture or mask can use it. The surface's shader does the slicing.

| Piece | Job |
|---|---|
| `NineSliceStyle` | Borders, image scale, edge tiling per axis, draw center. `Fitted` gives the borders as drawn. Raises `Changed` |
| `NineSliceRows` | `Slicing`: the style's rows |
| `NineSliceGuides` | The red, draggable border lines |
| `NineSlicePlaceholder` | The edit-mode drop zone while there is no picture |

| Good to know | Detail |
|---|---|
| Image scale | Borders get thicker, the box keeps its size. Not resampled |
| Tile | Whole tiles only, as Godot's `TileFit` |
| Borders | Each goes up to the size of one picture as shown, after turning (`NumberProperty.CurrentMax`; 4096 while there is none). Left + right wider than the picture or box shrink to fit, likewise top + bottom |
| No image | In edit mode (`EditMode.Editing`) a drop zone (as in the menus' image fields) says so, lighting up while an image is dragged over it |
| Guides | Built into `Surface`, so every 9-slice has them: nothing to wire up. They show while the widget around the surface is selected and the texture's settings window is open (`TextureStyle.SettingsOpen`, kept by `TextureWindow`). Many surfaces with one style, such as chat cards, each show them |
| Dragging guides | `EditMode` asks `NineSliceGuides.DragAt` for a `SettingDrag`: the setting follows the mouse, then one undo step. The selection is padded while they show |
| Padding | `OverlayWidget.SelectionPadding` draws the selection outline that many pixels outside the real bounds, so the picture's edges stay visible; clicks and bounds are unchanged |
| New image | The cell size and frames start over (whole image), in the same undo step |

Try it: `Add widget` > `Image`, then switch `9-slice` on in its texture settings.

## Sprite sheets

Plays a PNG cut into cells, or a GIF, as an animation. Reference:
`SpriteTestWidget` in `frontend/widgets/test/`.

| Piece                | Job                                                              |
|----------------------|------------------------------------------------------------------|
| `SpriteSheet`        | The file name and settings; `Load` and `Save` under a key prefix |
| `SpriteSheetFrames`  | `Build` gives `SpriteFrames` and the frame size; caches the file |
| `SpriteSheetRows`    | The file row and the settings; each only shown for its file type |

All are in `frontend/widgets/sprites/`, with `SpriteSheetClip`, which plays frames for drawing that has no player. A widget that draws on a `Surface` uses the texture input instead, which includes all of this.

### Settings

| Setting             | For | Range           | Default     | Key              |
|---------------------|-----|-----------------|-------------|------------------|
| File                | Both | PNG or GIF     | None        | `sprite`         |
| Cell width / height | PNG | 1 px to image   | Whole image | `sprite_cell_*`  |
| Frames              | PNG | 0 = all cells   | 0           | `sprite_frames`  |
| Frames per second   | PNG | 1-60            | 8           | `sprite_fps`     |
| Speed               | GIF | 0.1-5           | 1           | `sprite_speed`   |
| Filtering           | Both | Smooth, Pixelated | Smooth   | `sprite_pixelated` |

- Cells run left to right, then top to bottom.
- A cell size that doesn't divide the image: the remainder is ignored.

### Using it in a widget

| Step | Do                                                                                  |
|------|-------------------------------------------------------------------------------------|
| 1    | Hold a `SpriteSheet` (own key if there are several) and a `SpriteSheetFrames`       |
| 2    | `Load` and `Save` it in the widget's own `Load` and `Save`                          |
| 3    | Add `SpriteSheetRows.Create(label, sheet, set)` to the properties; `set` calls `actions.SetSetting` |
| 4    | Build an `AnimatedSprite2D` from `Build`; rebuild when the file or cutting changes  |
| 5    | Apply `Fps`, `Speed` and `Pixelated` without rebuilding, as `SpriteTestWidget._Process` does     |

`LayoutCleanup` keeps stored images named under `sprite` or `*_sprite`, so give another
sheet a key ending in `_sprite`.

Try it: `Add widget` > `Test` > `Sprite test`.

## Avatars (`frontend/avatars/`)

A Twitch user's picture, to show beside their message (issue #89).

| Piece | Job |
|---|---|
| `AvatarCache` | `Check(userId, out picture)`: `Unavailable`, `Loading` or `Ready`. The first call starts the lookup. Memory only, last 100 users, 150 px. Added by `Main` |
| `AvatarImage` | Bytes of a PNG, JPEG or WebP into a texture |
| `AvatarStyle` | Show, side, size, spacing, roundness; `Load`/`Save(file, section)` under `avatar_*` |
| `AvatarView` | The rounded picture (`avatar.gdshader`); follows the style |

| Step | Do |
|---|---|
| 1 | Hold an `AvatarStyle`; load and save it |
| 2 | While drawn, call `AvatarCache.Check(message.UserId, ...)` for what you will show, so it loads early |
| 3 | When `Ready`, give a `ChatCard` `Accessory = new AvatarView(style, picture)`; call `PlaceAccessory(AccessorySide, spacing)` every frame |

| Good to know | Detail |
|---|---|
| Signed out | `Unavailable`, also for a picture kept from before |
| Failures | Tried again after a minute; logged as a warning, never with the user's name |
| Wait | `DialogueWidget.Start` shows how a first message waits for it |

## Emotes (`frontend/emotes/`)

Pictures inside text, such as Twitch emotes (issue #27).

| Piece          | Job                                                                       |
|----------------|---------------------------------------------------------------------------|
| `EmoteRange`   | Where an emote is in a text, and its download (`backend/`); `Split` cuts the text |
| `TwitchEmotes` | Makes ranges for Twitch (`backend/`)                                      |
| `EmoteCache`   | `Get(range)`: the picture, or null while it downloads. Keeps `user://emotes/` |
| `EmotePicture` | One shared texture; `Animate()` every frame while shown                   |
| `EmoteLetter`  | The picture as one letter of a `RichTextLabel`: can move or stand in as a letter |

| Step | Do                                                                                |
|------|-----------------------------------------------------------------------------------|
| 1    | Split the text with `EmoteRange.Split`; show the word while `Get` gives null      |
| 2    | Add the picture with `AddImage(new EmoteLetter(picture) { ... }, width, height)`  |
| 3    | Every frame: `Animate()`, and `QueueRedraw()` after changing `Offset` or `Standing` |
| 4    | Show the text again once `Get` gives the picture                                  |

| Good to know | Detail |
|--------------|--------|
| Text effects | Don't move or change images; `EmoteLetter` does that. Typewriter hiding does work |
| Another provider | Make `EmoteRange`s with its own key prefix; nothing else changes |
| Reference | `ChatText.Emotes.cs` |

## Test widgets

| Rule | Detail |
|------|--------|
| Where | `frontend/widgets/test/`, under `Add widget` > `Test` |
| Purpose | Try a shared part before a real widget uses it; real widgets can start from it |
| Examples | `SurfaceTestWidget` (`test_surface`), `TextTestWidget` (`test_text`), `MotionTestWidget` (`test_motion`), `LetterTestWidget` (`test_letters`), `SpriteTestWidget` (`test_sprite`), `StateTestWidget` (`test_state`) |
