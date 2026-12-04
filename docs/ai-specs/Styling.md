# Spec: UI Styling and Icons

Status: all 3 iterations done.

Give the top bar, menus and tooltips one look, and add icons. Builds on [TopBar.md](TopBar.md) and [Tooltip.md](Tooltip.md).

## Look: a Godot Theme

```
theme.tres ──> project setting gui/theme/custom ──> bar, menus, tooltips
```

| Topic     | Choice                                                            |
|-----------|-------------------------------------------------------------------|
| Styling   | One `Theme` resource (built into Godot), no colours in code, except the purple and red in `Palette.cs` |
| Location  | `frontend/ui/theme/theme.tres`                                          |
| Covers    | `Button`, `MenuButton`, `PopupMenu`, `PanelContainer`, tooltips   |
| Colours   | Dark as now, plus one accent for hover and pressed                |
| Accent    | `#9146FF` (Twitch purple), a proposal                             |
| Font size | 16, as now                                                        |
| Tooltips  | Solid, near black |

## Icons: Font Awesome Free, as SVG

| Topic    | Choice                                                         |
|----------|----------------------------------------------------------------|
| Files    | Only the icons we use, in `frontend/ui/theme/icons/`                 |
| Licence  | CC BY 4.0: licence file and credit kept next to the icons      |
| Colour   | White fill, as the files render black otherwise                |
| Size     | 16 px high, set with `width` and `height` in the SVG                     |
| Code     | `MenuEntry` gets `Icon`; the element showing it applies it     |

| Item        | Icon              | Text kept |
|-------------|-------------------|-----------|
| `View`      | `eye`             | Yes       |
| `Edit mode` | `pen-to-square`   | Yes       |
| `↓`         | `arrow-down`      | No        |
| `_`         | `window-minimize` | No        |
| `X`         | `xmark`           | No        |

## Iterations

| # | Build                                  | Check                              |
|---|----------------------------------------|------------------------------------|
| 1 | Theme with colours and accent          | Bar, menus, tooltips share the look |
| 2 | `Icon` in `MenuEntry`, icons on the bar | Icons show, sharp and white        |
| 3 | Icons on menu lines                    | Show in menus and submenus         |

## Addition: hover colour per button

Status: done.

Buttons that do something drastic hover red instead of purple.

```
MenuEntry.Style ──> ActionButton sets ThemeTypeVariation ──> theme.tres picks the colours
```

| Topic   | Choice                                                                 |
|---------|------------------------------------------------------------------------|
| Setting | `MenuEntry` gets `Style`, the name of a theme type variation           |
| Colours | In `theme.tres` only: a `DangerButton` variation of `Button`           |
| Default | No `Style`: purple, as now                                             |
| Red     | Hover `#B22E30`, pressed `#8A2124`                         |
| Covers  | `ActionButton` and `Dropdown` buttons, not menu lines                  |

| Red                                     | Purple, as now                   |
|-----------------------------------------|----------------------------------|
| Top bar: close, rebuild                 | All other top bar buttons        |
| Modal: the `Close` and `Rebuild` button | `Cancel`, `Minimize`, modal `X`  |

`Modal.Confirm` gets an optional style for the button that goes ahead.

| # | Build                                | Check                                          |
|---|--------------------------------------|------------------------------------------------|
| 4 | `Style` and `DangerButton`           | The buttons in the red column hover red         |

## Widget menu

| Line        | Icon              | Hover  |
|-------------|-------------------|--------|
| Delete      | `trash-can`       | Red    |
| Duplicate   | `copy`            | Purple |
| Properties  | `pen-to-square`   | Purple |

Lines without an icon get an empty one in menus that have icons, so the texts line up.
