# Spec: Chat Widget Revamp

Status: agreed. Iterations 1 and 2 done.

Rebuild what the chat widget draws, from scratch: a box per message, the name in its
Twitch colour, white text and a role icon. Reading chat stays as in
[TwitchChat.md](TwitchChat.md). Lots of animation and styling options come later, so
the structure has to leave room for them.

```
┌──────────────────────────────── 🎥 ┐
│ SUPERACHI                          │  name: small, bold, capitals, Twitch colour
│ FRickle                            │  text: larger, bold, white, wraps
└────────────────────────────────────┘
        gap
┌──────────────────────────────── ⛨ ┐
│ SOMEMOD                            │
│ a longer message that wraps onto   │
│ a second line                      │
└────────────────────────────────────┘  newest at the bottom
```

## Look

| Part      | Choice                                                                  |
|-----------|-------------------------------------------------------------------------|
| Box       | One per message, dark grey, slightly see-through, as wide as the widget |
| Name      | Display name in capitals, in the user's colour                          |
| Text      | White, as typed                                                         |
| Role icon | Top right corner; none for ordinary viewers                             |
| Font      | Godot's default (Open Sans), made bold with `FontVariation`             |
| Styling   | `ChatPanel`, `ChatName`, `ChatText`, `ChatIcon` in `theme.tres`         |

## Name colour

| Case                      | Result                                                |
|---------------------------|-------------------------------------------------------|
| User picked a colour      | That colour (`color` tag)                             |
| Never picked one          | One of Twitch's 15 default colours, fixed per name    |
| Too dark to read on box   | Lightened until readable                              |

## Role icon

From the `badges` tag. One icon: the first row that matches.

| Role        | Icon (Font Awesome) | Colour |
|-------------|---------------------|--------|
| Broadcaster | `video`             | Red    |
| Moderator   | `shield-halved`     | Green  |
| VIP         | `gem`               | Pink   |
| Subscriber  | `star`              | Purple |

The `founder` badge counts as Subscriber.

## Data

```
IRC tags ──> IrcMessageParser ──> ChatMessage(Username, Text, Color, Role)
```

| Field   | Type       | Note                                                    |
|---------|------------|---------------------------------------------------------|
| `Color` | `string`   | `#RRGGBB` or empty; the backend makes no look decisions |
| `Role`  | `ChatRole` | `None`, `Subscriber`, `Vip`, `Moderator`, `Broadcaster` |

## Structure

```
ChatWidget            listens, adds and removes
└── list (VBoxContainer)
    └── ChatEntry     takes the space in the list
        └── ChatCard  draws the message; free to move, scale and fade
            ├── box
            ├── name, role icon
            └── text (RichTextLabel)
```

| Choice                           | Why it matters later                                         |
|----------------------------------|--------------------------------------------------------------|
| `ChatEntry` apart from `ChatCard` | A container resets its children's position and scale, so only a grandchild can be animated |
| Parts are separate nodes         | Each can be styled and animated on its own                   |
| Looks in theme variations        | A style option becomes an override; a preset, other variations |
| `RichTextLabel` for the text     | Per-letter effects (`RichTextEffect`) and inline emotes      |
| Text added with `AddText`        | Viewers' text is never read as BBCode; no escaping needed    |

Cards are built in code, as the other widgets are.

## Kept from today

Width and Height, `max_messages`, removing the oldest when full, horizontal flip
(aligns right and moves the icon to the left), channel field, saved layouts.

## Changes to existing code

| Piece                                    | Change                                       |
|------------------------------------------|----------------------------------------------|
| `ChatMessage`, `IrcMessageParser`        | The two new fields                           |
| `frontend/widgets/chat/`                 | `ChatWidget` moves here; `ChatEntry`, `ChatCard`, `NameColor` are new |
| `ChatMessageVisual.cs` and `.tscn`       | Removed                                      |
| `ChatContainer.tscn`, `ChatMessage.tscn` | Removed: empty and unused                    |
| `theme.tres`, `icons/`                   | The looks above and four icons               |

## Iterations

| #    | Build                                           | Check                                           |
|------|-------------------------------------------------|-------------------------------------------------|
| 1    | New fields, parsed from the tags                | Colour and role show in the log                 |
| 2    | `ChatEntry` and `ChatCard`: box, name, text; old files removed | Wraps, resizes, flips, oldest removed |
| ➡️ 3 | Name colours                                    | As on Twitch; dark colours readable             |
| 4    | Role icons                                      | Own message shows the camera                    |

## Open questions

| Question                                    | Suggestion                                        |
|---------------------------------------------|---------------------------------------------------|
| A box per message, or one behind all chat?  | Per message: it can animate with the message      |
| Red line left of your example: part of it?  | Leave it out for now                              |
| Which roles get an icon?                    | The four above; Prime, bits and so on later       |
| Twitch's own badge images instead?          | Later: they need a logged-in API call             |
| How to check roles you can't type yourself? | A temporary fake message per role while building  |

## Not included

- Animations and style settings (the next specs)
- Emotes
- Deletions and bans
