# Spec: Colour Picker

Status: all 4 iterations done.

Click a colour setting's swatch to pick a colour with the mouse, instead of only typing hex.

## Built into Godot

[ColorPickerButton](https://docs.godotengine.org/en/stable/classes/class_colorpickerbutton.html): a swatch button that opens a [ColorPicker](https://docs.godotengine.org/en/stable/classes/class_colorpicker.html) in a popup. It replaces the swatch in `ColorField`, so every colour setting gets it.

```
┌───┬─────────────────┬────┐
│ ↺ │ #1F1F21         │ ██ │ <- click
└───┴─────────────────┴────┘
                 ┌─────────┴──┐
                 │ square     │
                 │ hue bar    │
                 │ eyedropper │
                 └────────────┘
```

## What the popup shows

| Part | Shown | Setting | Why |
|---|---|---|---|
| Square and hue bar | Yes | `PickerShape` = HSV rectangle | The easy way to pick |
| Eyedropper | Yes | `SamplerVisible` | Copy a colour from the screen |
| Hex box | No | `HexVisible` | The row has one |
| Sliders and mode buttons | No | `SlidersVisible`, `ColorModesVisible` | Keeps it small |
| Swatches and recent colours | No | `PresetsVisible` | They would not be saved |
| Alpha, intensity | No | `EditAlpha`, `EditIntensity` | See-through has its own setting |

## Preview and undo

| Moment | Result |
|---|---|
| Dragging in the picker | The widget follows live; nothing recorded |
| Popup closes (click outside or `Esc`) | One undo step, from the colour before to the one picked; saved |
| Popup closes, colour unchanged | Nothing recorded |
| Typing hex, or reset | As now |

`ColorProperty` gets a `Preview`, as `NumberProperty` has:

```
color_changed ──> Preview(colour)
popup_closed  ──> Preview(before), then Set(picked)
```

`before` is restored first, as the history reads the old value from the settings.

## Iterations

| # | Build | Check |
|---|---|---|
| 1 | `ColorPickerButton` as the swatch; `Preview` and one undo step | Live preview; one `Ctrl+Z` restores; colour survives a restart |
| 2 | Hide the parts listed above | Popup is small and stays on screen, also near the edges |
| 3 | Style the button and popup in `theme.tres` | Matches the config menu |
| 4 | Chat: own colours for message text and usernames, and text matching the name | Both preview live, undo and survive a restart; off looks as before |

## Step 4: chat colours

On the chat's content tab, each in its font's group:

| Group | Row | Default | Result |
|---|---|---|---|
| Message font | `Colour` | White | Colour of all message text |
| Message font | `Match name colour` (slider, 0 to 1) | 0 | Mixes the text from `Colour` (0) to the sender's name colour (1) |
| Name font | `One colour for all names` (toggle) | Off | Off: each user's Twitch colour, as now |
| Name font | `Colour` | White | Used for every name while the toggle is on |

| Case | Result |
|---|---|
| Text mix | `Colour.Lerp(name colour, slider)` |
| Name colour in the mix | The one shown on the name: Twitch's after lightening or darkening, or the single name colour |
| Highlighted words | Keep the highlight colour |
| Picked name colour hard to read on the card | Used as picked: the automatic lightening or darkening is only for Twitch colours |
| Cards already on screen | Follow at once |
| Name beside the text or above it | Same colours |

Saved per chat widget, as `text_color`, `text_name_mix`, `one_name_color` and `name_color`.

## To check while building

| Risk | If it fails |
|---|---|
| Eyedropper may not read colours from other programs | Accept, or hide it |
| Popup open while its menu closes (widget deleted, edit mode off) | Close the popup with it, without losing the picked colour |
| Popup not captured by OBS | Nothing expected: Godot draws popups inside the window by default |

## Not included

Saved favourite colours.
