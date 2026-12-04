# Config Panels

Floating panels with settings. Follow the clock widget's config menu (one page) or
the chat widget's (tabs).

| Rule | Detail |
|------|--------|
| Frame | `FloatingPanel`, with the `FrostedPanel` look and `Frost.Apply` |
| Settings | Described as `WidgetProperty` records in `ConfigGroup`s, shown by `ConfigPage` |
| Never | Add `PropertyRow`s straight to the panel: it stretches to the screen's height |
| One page | 340 wide, at least 160 high, height follows the settings (`FitHeight`) |
| Tabs | A fixed 480 x 560, as `ConfigMenu` does |
| Spacing | A separator below the title, `Padding / 2` below the list |
| Animation | `PopInSequence.Play` on the page |
| Closing | The close button and Escape |
| Check | Look at it in the game next to a widget's menu |
