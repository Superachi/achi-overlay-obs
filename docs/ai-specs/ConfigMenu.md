# Spec: Config Menu and Frosted Glass

Status: agreed, except the open questions. Iterations 1 and 3 done.

A larger menu for widgets with many options, with tabs and a scrolling list of
options. Its background looks like frosted glass, an effect other things can use
later. Function comes first. Chat is the first to use it, see
[ChatWidget.md](ChatWidget.md).

```
│          Chat 1 - Properties        [X] │  title, centred: drag to move
├──────────────────────────────────────────┤
│ [Chat]  [Layout]  [Effects]              │  tab buttons, as in the top bar
├──────────────────────────────────────────┤
│ Size                                    ▲│  faded group title
│ Scale                                   █│  name
│ ↻ [ 1.00 ]  ──●───                      █│  reset, box, slider
│ Width                                   ░│
│ ↻ [  395 ]                              ░│  scrolls
│ ──────────────────────────────────────  ░│  separator between groups
│ Next group                              ▼│
└──────────────────────────────────────────┘
```

## Rows

| Topic        | Choice                                                          |
|--------------|-----------------------------------------------------------------|
| Setting      | Name on its own line, reset, box and slider underneath          |
| Long name    | Wraps; the menu never widens                                    |
| Text box     | As wide as the menu, from its left edge                         |
| Multiline text | `TextArea`: drag its bottom right corner to resize; Enter adds a line |
| Scrollbar      | A gap to the rows while it shows; it ends above the menu's grip |
| Box past the menu | The menu grows with it, wider or higher, within the free screen area |
| Group        | Small, faded, italic title (`GroupTitle` in `theme.tres`), then its settings   |
| Between groups | `HSeparator`                                                  |

The Properties panel keeps name and controls on one line.

## Behaviour

| Case               | Result                                                       |
|--------------------|--------------------------------------------------------------|
| Opened by          | `Properties` in the widget's menu; the icon tells which opens |
| Which widgets      | Chat only; others keep the Properties panel                  |
| Blocking           | No: no darkening, and widgets stay usable beside it          |
| Opens at           | Middle of the screen, clear of the top bar                   |
| Size               | Opens at 480 x 560; switching tabs never changes it          |
| Resize             | Drag the bottom right corner (`ResizeGrip`): 480 x 560 at least; not remembered |
| Resize grips       | See-through white dots (`grip` icon) on the menu and on multiline text   |
| Title              | `<widget> - Properties`, centred and bigger; drag to move    |
| Closes             | `X`, Escape, selecting something else, leaving edit mode     |
| Changes            | Seen at once; undo and redo as in the Properties panel       |
| One at a time      | Opening it closes the Properties panel, and the reverse      |
| Appear, disappear  | `Transition` with `TransitionStyle.Pop`                      |
| Settings           | Pop in one after another, on opening and on selecting a tab (`PopInSequence`, `PopInSlot`) |
| Stream             | OBS captures the window, so viewers can see it               |

## Menu icon

The line is always called `Properties`.

| Opens            | Icon (Font Awesome) | Widgets    |
|------------------|---------------------|------------|
| Config menu      | `wrench`            | Chat       |
| Properties panel | `gear` (a cog)      | All others |

`gear` replaces today's `pen-to-square` on this line; `Edit mode` in the top bar keeps it.

## Mouse wheel

In the config menu the wheel scrolls the list. It changes a number only after its box
is clicked into. The Properties panel stays as it is.

The wheel glides the list instead of jumping, with `SmoothScroll` (a `ScrollContainer`
with `SmoothValue`, in `frontend/ui/controls/`). Dragging the scrollbar is unchanged.

## Tabs for chat

Dummy rows for now (`ChatDummyTabs`); the real ones below come in iteration 2.

| Tab     | Rows                  |
|---------|-----------------------|
| Chat    | Channel               |
| Layout  | Scale, Width, Height  |
| Effects | Transparency, Dim     |

## Structure

```
ConfigMenu (PanelContainer, frosted)
├── title bar
├── HSeparator
├── tab buttons (ToggleButton, one ButtonGroup)
├── HSeparator
└── per tab: ScrollContainer ── VBoxContainer ── rows
```

| Piece                    | Job                                                           |
|--------------------------|---------------------------------------------------------------|
| `FloatingPanel`          | New base of `ConfigMenu` and `PropertiesPanel`: title bar, drag, close, fade |
| `PropertyRow`            | New: the control for one `WidgetProperty`                     |
| `ConfigTab`              | Record: a name, its `ConfigGroup`s (title and rows), a tooltip |
| `ConfigMenu`             | New, in `frontend/edit/`; knows nothing about chat            |
| `OverlayWidget`          | `ConfigTabs(actions)`: empty by default, meaning no menu      |
| `ChatWidget`             | Returns the tabs above                                        |
| `NumberField`, `TextField` | Reused; `NumberField` gets the wheel rule above               |
| `WidgetActions`          | `PropertiesEntry` picks the icon and what opens               |
| `icons/`                 | `wrench.svg` and `gear.svg`                                   |
| `theme.tres`             | Looks for the scrollbar and frosted panel                     |

Tab buttons are the top bar's `ToggleButton`, so they are spaced apart, animate and
have a tooltip, but no radio dot. Godot's `TabContainer` can't animate its tabs, so it isn't used.

The title, tab buttons, reset buttons and, in a tab without reset buttons, the labels
all start at the same left edge.

## Frosted glass

```
what is already drawn ──> BackBufferCopy ──> frosted.gdshader ──> blurred, then tinted
```

| Topic      | Choice                                                                  |
|------------|-------------------------------------------------------------------------|
| Reuse      | `Frost.Apply(control)`, in `frontend/ui/effects/`: works on any control with a panel style |
| Shader     | Reads the screen (`hint_screen_texture`) at a smaller mipmap, as in Godot's docs on screen-reading shaders |
| Shape      | The panel style's, so rounded corners stay                              |
| Tint       | The panel style's colour and alpha, from `theme.tres`                   |
| Fading     | Follows the control's `Modulate`                                        |
| Overlap    | Each use copies the screen again, so glass over glass blurs both        |
| Children   | Text and controls on top stay sharp                                     |

**Limit:** a shader only sees what Godot draws. The game capture and other OBS
sources are not part of it, so they are never blurred.

## Iterations

| #    | Build                                              | Check                                          |
|------|----------------------------------------------------|------------------------------------------------|
| 1    | `ConfigMenu` with title, drag, close, tabs with dummy rows; the two icons | Opens from the chat's menu; all ways of closing; right icon per widget |
| ➡️ 2 | Real rows instead of the dummies                   | Changes, undo, reset, channel                  |
| 3    | Smooth scrolling and the mouse wheel (built early) | On the dummy rows; no value changes by accident |
| 4    | Frosted glass                                      | Blurs widgets behind it, also while moving and fading |

## Open questions

| Question                                       | Suggestion                                        |
|------------------------------------------------|---------------------------------------------------|
| Move other widgets to this menu too?           | Later, if it works well                           |
| Frost the Properties panel, modals and menus?  | Later                                             |
| Remember the position and the open tab?        | Until the game closes                             |

## Not included

- New chat options
- Blur strength as a user setting
