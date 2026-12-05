# Spec: Config Menu and Frosted Glass

Status: agreed, except the open questions. All iterations done.

Every widget's properties menu, with tabs or a single page and a scrolling list of
settings. Its background looks like frosted glass, an effect other things can use
later. It replaced the small Properties panel. See also [ChatWidget.md](ChatWidget.md).

```
│ ⚙ Chat 1 - Properties                [X] │  title, left: drag to move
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
| Long name    | Wraps; names don't widen the menu                               |
| Slider       | Stretches over what its row has left, at least 140              |
| Text box     | As wide as the menu, from its left edge                         |
| Multiline text | `TextArea`: drag its bottom right corner to resize; Enter adds a line |
| Scrollbar      | A gap to the rows while it shows; it ends above the menu's grip |
| Box past the menu | The menu grows with it, wider or higher, within the free screen area |
| Group        | Small, faded, italic title (`GroupTitle` in `theme.tres`), then its settings   |
| Between groups | `HSeparator`                                                  |

## Behaviour

| Case               | Result                                                       |
|--------------------|--------------------------------------------------------------|
| One page only      | No tab buttons or their line: the settings follow the title  |
| Opened by          | `Properties` in the widget's menu, with a `wrench` icon      |
| Which widgets      | All; chat has tabs, the others one page                      |
| Blocking           | No: no darkening, and widgets stay usable beside it          |
| Opens at           | Beside the widget, or else at the mouse                      |
| Width              | What the widest tab, the tab buttons or the title need, at least 340 |
| Height with tabs   | The tallest tab, worked out on opening; switching tabs and searching never change it |
| Height, one page   | Follows its settings                                         |
| Tallest by itself  | 60% of the window's height, at least 160; then the list scrolls |
| Resize             | Drag the bottom right corner (`ResizeGrip`): from 340 x 160 up to the free screen area; not remembered |
| Resize grips       | See-through white dots (`grip` icon) on the menu and on multiline text   |
| Title              | `<widget> - Properties`, left, after a `gear` icon, bold and a bit bigger; drag to move  |
| Closes             | `X`, Escape, selecting something else, leaving edit mode     |
| Changes            | Seen at once; undo and redo as in the Properties panel       |
| One at a time      | Opening another closes the first                             |
| Appear, disappear  | `Transition` with `TransitionStyle.Pop`                      |
| Settings           | Pop in one after another, on opening and on selecting a tab (`PopInSequence`, `PopInSlot`) |
| Stream             | OBS captures the window, so viewers can see it               |

## Measuring tabs

```
open, see-through ──> show all pages ──> measure ──> show the open tab ──> size, place, appear
```

A hidden page isn't laid out, so its wrapped text can't be measured. A tab dragged
narrower than it needs grows the menu again when opened.

## Mouse wheel

In the config menu the wheel scrolls the list. It changes a number only after its box
is clicked into. 
The wheel glides the list instead of jumping, with `SmoothScroll` (a `ScrollContainer`
with `SmoothValue`, in `frontend/ui/controls/`). Dragging the scrollbar is unchanged.

## Tabs for chat

See [ChatCustomization.md](ChatCustomization.md).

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
| `FloatingPanel`          | Base of `ConfigMenu`: title bar, drag, close, fade            |
| `FloatingPanel.Sizing.cs` | `FitHeight` for one page, `FitPages` for tabs; the height limit |
| `PropertyRow`            | New: the control for one `WidgetProperty`                     |
| `ConfigTab`              | Record: a name, its `ConfigGroup`s (title and rows), a tooltip |
| `ConfigMenu`             | New, in `frontend/edit/config-menu/`; knows nothing about chat            |
| `OverlayWidget`          | `ConfigTabs(actions)`: by default one page with `Properties`  |
| `ConfigPage`             | Builds one page                                               |
| `ChatWidget`             | Returns the tabs of `ChatTabs`                                |
| `NumberField`, `TextField` | Reused; `NumberField` gets the wheel rule above               |
| `icons/`                 | `wrench.svg`                                                  |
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
| Tint       | The panel style's colour and alpha: `FrostedPanel` in `theme.tres`      |
| Blur       | 24 screen pixels, the `blur` uniform in the shader                      |
| Fading     | Follows the control's `Modulate`                                        |
| Overlap    | Each use copies the screen again, so glass over glass blurs both        |
| Children   | Text and controls on top stay sharp                                     |

**Limit:** a shader only sees what Godot draws. The game capture and other OBS
sources are not part of it, so they are never blurred.

## Iterations

| #    | Build                                              | Check                                          |
|------|----------------------------------------------------|------------------------------------------------|
| 1    | `ConfigMenu` with title, drag, close, tabs with dummy rows; the two icons | Opens from the chat's menu; all ways of closing; right icon per widget |
| 2    | Real rows instead of the dummies                   | Changes, undo, reset, channel                  |
| 3    | Smooth scrolling and the mouse wheel (built early) | On the dummy rows; no value changes by accident |
| 4    | Frosted glass                                      | Blurs widgets behind it, also while moving and fading |

## Open questions

| Question                                       | Suggestion                                        |
|------------------------------------------------|---------------------------------------------------|
| Frost modals and menus?                        | Later                                             |
| Remember the position and the open tab?        | Until the game closes                             |

## Not included

- New chat options
- Blur strength as a user setting
