# Spec: UI Styling and Icons

Status: draft, not agreed. Starts after [TopBar.md](TopBar.md) is done.

Give the top bar, buttons and menus one look, and add icons.

## Look: a Godot Theme

```
theme.tres ──> TopBar's root control ──> buttons inherit it
```

| Topic      | Choice                                                        |
|------------|---------------------------------------------------------------|
| Styling    | One `Theme` resource (built into Godot), no colours in code   |
| Covers     | `Button`, `MenuButton`, `PopupMenu`, `PanelContainer`, font size |
| Menus      | Check that `PopupMenu` windows pick up the theme              |

## Icons: SVG files

| Topic    | Choice                                                    |
|----------|-----------------------------------------------------------|
| Format   | SVG, imported by Godot; only the icons we use             |
| Buttons  | `Button.Icon`                                             |
| Menus    | `PopupMenu.AddIconItem`                                   |
| Entries  | `MenuEntry` and `ActionButton` get an optional icon       |
| Colour   | White fill, as many sets render black                     |
| Size     | Set with the SVG import scale                             |
| Location | `frontend/ui/icons/`, with the set's licence file         |

An icon font was the alternative: every icon at once, but unreadable code points in code.

## Iterations

| # | Build                               | Check                               |
|---|-------------------------------------|-------------------------------------|
| 1 | Theme with font size and colours    | Bar and menus share the new look    |
| 2 | One icon on a button                | Icon shows, sharp and white         |
| 3 | Optional icon on menu entries       | Icons show in menus and submenus    |

## Open questions

| Question  | Options                                                             |
|-----------|---------------------------------------------------------------------|
| Icon set  | Font Awesome Free (CC BY 4.0, credit), Lucide (ISC), Material Symbols (Apache 2.0) |
| Colours   | Dark like now, or something matching the stream                     |
| Font size | To be picked on screen                                              |

## Known issues

| Issue | Notes |
|---|---|
| Submenu blinks when its parent item is clicked | Cosmetic; cause unknown. Look again when restyling menus |
