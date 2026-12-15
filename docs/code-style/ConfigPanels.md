# Config Panels

Floating panels with settings. Follow the reserved space's config menu (one page) or
the chat widget's (tabs).

| Rule | Detail |
|------|--------|
| Frame | `FloatingPanel`, with the `FrostedPanel` look and `Frost.Apply` |
| Parent | `EditMode.Panels`, so every panel can come to the front of the others |
| Settings | Described as `WidgetProperty` records in `ConfigGroup`s, shown by `ConfigPage` |
| Never | Add `PropertyRow`s straight to the panel: it stretches to the screen's height |
| One page | At least 340 x 160, height follows the settings (`FitHeight`) |
| Tabs | Sized for the first one, then only grow (see Tabs) |
| Size | Never fixed: width follows the content; by itself no higher than 60% of the window |
| Spacing | A separator below the title, `Padding / 2` below the list |
| Opening | Override `Open`: `await Prepare(...)`, stop if false, then `base.Open()` (see below) |
| Animation | `PopInSequence.Play` on the page, after `base.Open()` |
| Closing | The close button and Escape |
| Check | Look at it in the game next to a widget's menu |

## Building rows over frames

A `ConfigPage` starts empty, so that opening a big menu doesn't freeze the overlay.

| Rule | Detail |
|------|--------|
| Who builds | The page itself, while shown: rows for 8 ms per frame (`RowBudget`) |
| Opening | `Prepare` waits for the shown page, then sizes the panel for it |
| Meanwhile | Clicks and drops pass the panel by; skip its shortcuts while `IsUnseen` (`Visible` is true during sizing) |
| Closed meanwhile | `Prepare` returns false: don't show |
| Rows | Don't expect them in the constructor or `_Ready`, or at all on a tab that was never opened |
| Cheap fields | A row is the smallest step: make costly parts on first use, as `ColorField` does its picker |
| Other long lists | `FrameBudget.Run`, as `SystemFontPicker` does |

## Tabs

Only the tab being looked at costs anything.

| Rule | Detail |
|------|--------|
| First opening | A tab builds when first shown; its rows pop in from the top. After that it shows at once |
| Scrollbar | Held back while rows load or are revealed (`HoldScrollbar`), so it appears once, after the panel has grown |
| Hidden | The page has `ProcessMode = Disabled`; switching away mid-build pauses the building |
| Fields | Never rely on updating while hidden: they catch up on the first frame shown again |
| Hiding something | Don't wait for a frame to clean up; use `VisibilityChanged`, as `Tooltip` does |
| Search | Answered from the `ConfigTab` (group titles, labels, `Shown`), so unopened tabs are found |
| `Shown` | Must work without the tab's rows having been built |
| Size | Grows for a bigger tab, or when a setting reveals more rows (`GrowWithPage`); never shrinks, not during a search |
| User's size | After the grip or a text box is dragged, a config menu no longer grows by itself |

## Live meters

A row that isn't a field: `MeterProperty(label, threshold, active)`, drawn by `PropertyRow` as a `MeterField` (a `LevelMeter`). It calls `Microphone.Need()` only while its page is on screen **and** `active()` is true, so an open settings window doesn't keep the microphone open for a hidden widget.

## Linked windows

A second panel that belongs to another one, joined to it by a dotted line. In
`frontend/edit/floating-panel/`.

| Use a        | When                                                                      |
|--------------|---------------------------------------------------------------------------|
| Linked window | Extensive settings or a long list; the rest of the overlay stays usable  |
| `Modal`      | A question that has to be answered first                                  |

| Step | Do                                                                                   |
|------|--------------------------------------------------------------------------------------|
| 1    | Describe it: `new LinkedWindow(title, () => content)`                                |
| 2    | Open it only with a `LinkedButton`, which adds the window icon and toggles the window |
| 3    | For settings, give a visible `ConfigPage` as content: `LinkedPanel` builds and sizes it |
| 4    | Send every change through `WidgetActions`, so each is its own undo step              |

Among a widget's settings, list a `LinkedProperty`: it makes the `LinkedButton`.
Config search finds it by its label, not what is in its window.

References: `SoundWindow` and `ChatMotionWindow` (settings), `SystemFontPicker` (a list).

| Behaviour | Detail |
|-----------|--------|
| Closing | With its owner, by its close button, `Escape`, or its button |
| Order | The panel last clicked is in front, and gets `Escape` first |
| Dropped files | A `FileField` under another panel takes none |
| Line | Its look is only in `LinkLine` |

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
