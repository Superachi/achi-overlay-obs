# Spec: UI Styling and Icons

Status: all 3 iterations done.

Give the top bar, menus and tooltips one look, and add icons. Builds on [TopBar.md](TopBar.md) and [Tooltip.md](Tooltip.md).

## Look: a Godot Theme

```
theme.tres ──> project setting gui/theme/custom ──> bar, menus, tooltips
```

| Topic     | Choice                                                            |
|-----------|-------------------------------------------------------------------|
| Styling   | One `Theme` resource (built into Godot), no colours in code       |
| Location  | `frontend/ui/theme.tres`                                          |
| Covers    | `Button`, `MenuButton`, `PopupMenu`, `PanelContainer`, tooltips   |
| Colours   | Dark as now, plus one accent for hover and pressed                |
| Accent    | `#9146FF` (Twitch purple), a proposal                             |
| Font size | 16, as now                                                        |
| Tooltips  | Stay see-through                                                  |

## Icons: Font Awesome Free, as SVG

| Topic    | Choice                                                         |
|----------|----------------------------------------------------------------|
| Files    | Only the icons we use, in `frontend/ui/icons/`                 |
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

## Known issues

| Issue | Notes |
|---|---|
| Submenu blinks when its parent item is clicked | Cosmetic; cause unknown. Still there with the new theme; left as is |
