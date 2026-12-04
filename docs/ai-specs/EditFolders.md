# Spec: Edit Folder Layout

Status: done.

Split `frontend/edit/` (29 source files) as
[FolderStructure.md](../code-style/FolderStructure.md) describes. Moves only, no
behaviour changes. No other folder is over the limit.

## Layout

```
frontend/edit/          EditMode, EditHistory, WidgetActions, WidgetMenu, KeyRepeat
├── config-menu/        the menu that opens beside a widget
├── properties/         what a widget offers as settings
├── selection/          what is drawn around the selected widget
└── drag/               moving, resizing and scaling with the mouse
```

| New folder     | Files |
|----------------|-------|
| `config-menu/` | `ConfigMenu`, `ConfigPage`, `ConfigSearch`, `ConfigTab`, `ConfigTabBar`, `FloatingPanel`, `PropertyRow`, `SettingSearch` |
| `properties/`  | `WidgetProperty`, `ButtonProperty`, `ChoiceProperty`, `ColorProperty`, `NumberProperty`, `TextProperty`, `ToggleProperty` |
| `selection/`   | `Selection`, `SelectionBox`, `SelectionOutline`, `SelectionTag` |
| `drag/`        | `WidgetDrag`, `MoveDrag`, `ResizeDrag`, `ScaleDrag` |

One file leaves `edit/`:

| File         | To                      | Why                                          |
|--------------|-------------------------|----------------------------------------------|
| `ResizeGrip` | `frontend/ui/controls/` | A general control, also used by `TextArea`   |

## References

| What                      | Change                                                   |
|---------------------------|----------------------------------------------------------|
| `res://` paths, scenes    | None point into `edit/`                                  |
| C# code                   | None: there are no namespaces                            |
| `SelectionAnimation.md`   | `SelectionOutline` is in `frontend/edit/selection/`      |
| `ConfigMenu.md`           | `ConfigMenu` is in `frontend/edit/config-menu/`          |

## Iterations

| #    | Build                              | Check                                            |
|------|------------------------------------|--------------------------------------------------|
| 1    | All moves and doc paths, one commit | Builds; select, drag, resize, scale, config menu and its search, undo, a resizable text box |

Close the Godot editor first. Move each `.cs` with its `.uid`, using `git mv`.

## Not included

| What | Where it belongs |
|------|------------------|
| Splitting `EditHistory`, `EditMode`, `WidgetActions` (over 200 lines) | [Cleanup.md](Cleanup.md); their parts then follow the splitting rule |
| Moving `ChatMessageVisual`, `SmoothValue`, `SineWave` | [Cleanup.md](Cleanup.md), iteration 2 |
