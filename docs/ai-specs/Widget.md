# Spec: Overlay Widgets

Status: all 4 iterations done.

A widget is a thing on the overlay that can be moved, scaled and layered, and is saved to a file.

## Inheritance

```
Control (Godot)
└── OverlayWidget        position, scale, layer, save/load
    ├── ImageWidget      + image file
    └── BoxWidget        + width, height
        ├── ChatWidget   + chat settings
        ├── LogWidget
        └── SpaceWidget
```

## Base: `OverlayWidget`

| Property | Godot built-in | Notes                                     |
|----------|----------------|-------------------------------------------|
| Id       | `Name`         | Unique; section name in the file          |
| Position | `Position`     | Top-left corner on the 1920x1080 canvas   |
| Scale    | `Scale`        | One number; affects all children evenly   |
| Layer    | `ZIndex`       | Higher draws on top                       |

## How subclasses add properties

```csharp
// OverlayWidget: handles the shared values
public virtual void Load(ConfigFile file) { /* position, scale, layer */ }
public virtual void Save(ConfigFile file) { /* position, scale, layer */ }

// ChatWidget: calls the base, then adds its own
public override void Load(ConfigFile file)
{
	base.Load(file);
	// width, height, max_messages
}
```

| Rule                                             | Why                                |
|--------------------------------------------------|------------------------------------|
| Always call `base` in `Load`, `Save`, `_Ready`   | Otherwise shared behaviour is lost |
| Settings only one kind needs go in that subclass | Keeps the base small               |
| Add a middle class only to share real code       | Fewer levels are easier to follow  |

## Scale and size are different

| Change         | Owner      | Effect on chat                   |
|----------------|------------|----------------------------------|
| Scale          | Base       | Everything gets bigger, text too |
| Width / height | ChatWidget | Text rewraps, font stays         |

## `ChatWidget` settings

Replaces `ChatOverlay`. `ChatMessageVisual` stays as its child.

| Setting        | Default | Meaning                                  |
|----------------|---------|------------------------------------------|
| `width`        | 395     | Where text wraps                         |
| `height`       | 310     | Oldest messages are removed beyond this  |
| `max_messages` | 20      | Moves here from `config.cfg`             |

## File: `user://layout.cfg`

```ini
[chat]
type="chat"
position=Vector2(1511, 600)
scale=1.0
layer=10
width=395
height=310
max_messages=20
```

| Case                  | Behaviour                      |
|-----------------------|--------------------------------|
| File missing          | Created with a default chat    |
| Value missing         | Default used                   |
| `type` missing        | Section name used as the type  |
| Unknown `type`        | Warning logged, section skipped |

## Iterations

| # | Build                                        | Check                                   |
|---|----------------------------------------------|-----------------------------------------|
| 1 | `OverlayWidget` with load and save           | It builds                               |
| 2 | `ChatWidget` replaces `ChatOverlay`          | Chat still shows                        |
| 3 | Load `layout.cfg` at startup                 | Editing the file moves and scales chat  |
| 4 | Chat's own settings                          | Width rewraps, height trims             |

Code goes in `frontend/widgets/`.

Later: `ImageWidget` and edit mode, see [Overlay.md](Overlay.md).

## Open questions

| Question                                          | Suggestion                        |
|---------------------------------------------------|-----------------------------------|
| Chat grows from the top or the bottom of its box? | Bottom, newest at the bottom edge |
