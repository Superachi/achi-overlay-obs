# Config Panels

Floating panels with settings. Follow the clock widget's config menu (one page) or
the chat widget's (tabs).

| Rule | Detail |
|------|--------|
| Frame | `FloatingPanel`, with the `FrostedPanel` look and `Frost.Apply` |
| Settings | Described as `WidgetProperty` records in `ConfigGroup`s, shown by `ConfigPage` |
| Never | Add `PropertyRow`s straight to the panel: it stretches to the screen's height |
| One page | At least 340 x 160, height follows the settings (`FitHeight`) |
| Tabs | As high as the tallest one, worked out once (`FitPages`), as `ConfigMenu` does |
| Size | Never fixed: width follows the content; by itself no higher than 60% of the window |
| Spacing | A separator below the title, `Padding / 2` below the list |
| Animation | `PopInSequence.Play` on the page |
| Closing | The close button and Escape |
| Check | Look at it in the game next to a widget's menu |

## Tooltips on settings

Every `WidgetProperty` has a compulsory `Tooltip` (`required`, so a setting without one doesn't compile).

| Rule | Detail |
|------|--------|
| Always | A new setting always gets a tooltip, in the same change that adds it |
| Where | Next to the setting's definition; shared builders (`ChatRows`, `SoundRow`) take it as a parameter |
| Style | One or two plain sentences; say what 0 or 1 does; no jargon |
| Shown | On the name, after a small dot (`·`); on a button, without the dot |
| Not for | Group titles, the top bar, the right-click menu |
| Long text | `Tooltip` wraps it at about 300 px |
