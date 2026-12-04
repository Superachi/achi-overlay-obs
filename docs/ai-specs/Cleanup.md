# Spec: Cleanup

Status: proposal, to be agreed.

Structure and maintainability fixes from a codebase review. No new features, and no
change in behaviour except where the table says so.

## Iterations

| #    | Build | Check |
|------|-------|-------|
| ➡️ 1 | Remove leftovers | Builds; chat messages show |
| 2    | Move files to where they belong | Builds, imports; chat, gliding and pulsing work |
| 3    | Small fixes | Top bar, modals and config menu look the same; one undo reverts a scrolled width |
| 4    | Tests for logic and layout cleanup | Tests pass |
| 5    | Widgets declare their own settings | Every widget's menu, undo, reset and saved layout as before |
| 6    | One registry of widget kinds | Add menu, loading, duplicating and first run as before |
| 7    | A widget host node | Added, copied and dropped chat widgets all receive messages |

## 1. Leftovers

| Remove | Why |
|--------|-----|
| `ChatContainer.tscn`, `ChatMessage.tscn` | Not referenced |
| `Main._Process`, `ChatMessageVisual._Process` | Empty |
| Template comments and unused `using`s in those two files | Noise |
| `ChatMessageVisual.SetMessage`, `Delete` | Only wrap `Message` and `QueueFree` |

## 2. Moves

| What | From | To |
|------|------|----|
| `ChatMessageVisual.cs`, `.tscn` | root | `frontend/widgets/` |
| `SmoothValue`, `SineWave` | `backend/components/` | `frontend/ui/animation/` |

Use `git mv`, with the `.uid` files, and update the paths in `ChatWidget` and the
scene. Close the Godot editor first.

## 3. Small fixes

| Fix | Detail |
|-----|--------|
| Width and Height scrolling | Merges into one undo step, as other numbers do (behaviour change) |
| Four-sided margins | One helper for `TopBar`, `Modal` and `FloatingPanel` |
| `ChatWidget.Listen` | Unsubscribe in `_ExitTree`, as `LogWidget` does |
| Member order | Follow [FileOrganization.md](../code-style/FileOrganization.md), and add where constructors go |

## 4. Tests

| Covered | Cases |
|---------|-------|
| `IrcMessageParser` | Tags, no display name, `/me`, non-chat lines |
| `TwitchChannel.Normalize` | `#`, capitals, empty, invalid |
| `AspectRatio` | Exact, near, neither |
| `LayoutCleanup` | Removes deleted sections; keeps images still in use |

## 5 to 7. Widget structure

| Now | After |
|-----|-------|
| `WidgetActions` checks for `ClockWidget` and has `BlurProperty`, `ChannelProperty` | It only offers building blocks; each widget lists its own settings |
| Type names repeated in `LayoutLoader`, each `Type` and the add menu | One list of type name, menu label and factory |
| `Main` watches `ChildEnteredTree`; widgets sit among UI nodes | A host node adds, lists and connects widgets |

The layout file format stays the same. `WidgetActions`, `EditHistory`, `EditMode`
and `TopBar` are over 200 lines: split where these changes make it natural.

## Open questions

| Question | Suggestion |
|----------|------------|
| Test framework? | Check Godot's docs and the options when iteration 4 starts |
| `IChatSource.Leave`, never called? | Keep: it completes the contract |
| Add namespaces? | Not now |
| Godot path hard-coded in the run scripts? | Leave: one PC |
| README or architecture overview? | A short one after iteration 7 |

## Not included

- Real chat settings in the config menu: iteration 2 of [ConfigMenu.md](ConfigMenu.md). Do it before iteration 5, as both touch widget settings.
