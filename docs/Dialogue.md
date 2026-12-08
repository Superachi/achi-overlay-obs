# Dialogue widget

Chat one message at a time in a box (type `dialogue`, [spec #42](https://github.com/Superachi/achi-overlay-obs/issues/42)). Code: `frontend/widgets/dialogue/`.

## Flow

```mermaid
flowchart LR
    chat[Chat source or Test tab] --> queue[DialogueQueue]
    queue -- full --> dropped[Oldest skipped, logged]
    queue -- next --> card[ChatCard in DialogueBox]
    card -- time up and typed --> gap[Between messages]
    gap --> queue
```

## Time on screen

`min(max(base + letters × per letter, min), max)`

| Rule | Detail |
|---|---|
| Letters | Spaces count; an emote counts as one |
| Min above max | Max wins |
| Typewriter | The whole text stays for min after the last letter, also past max. Min above max: max |
| When it applies | Read as a message appears; a change counts from the next one |

## Pieces

| Piece | Job |
|---|---|
| `DialogueWidget` | Takes chat, owns the queue and the timer, brings the box in and out |
| `DialogueQueue<T>` | Oldest first, drops the oldest when full. No nodes: reuse it for anything shown one at a time |
| `DialogueTiming` | Letters and seconds, as plain functions |
| `DialogueSettings` | Timing and queue settings |
| `DialogueBox` | The box: enters and leaves, holds one card, grows upward for a long message |
| `DialogueTabs` | The config menu |

## Behaviour

| When | Then |
|---|---|
| Hidden or deleted | Messages wait (up to `Max queue`), nothing plays |
| `Hide when empty` on | The box leaves when no message is left, with the last one still in it. Edit mode keeps the box, empty |
| Restart, copy, loading a layout | The queue starts empty: it is not saved |

## Extending

| To change | Edit |
|---|---|
| The look | `DialogueWidget.Style` is a `ChatStyle`: add rows to `DialogueTabs` for the settings it already has (card, fonts, name position) |
| The timing | `DialogueTiming`, `DialogueSettings`, `DialogueTabs` |
| What gets queued, such as skipping commands | `DialogueWidget.Receive` |

Shared with the chat widget: `ChatCard`, `ChatCardMotion`, `ChatSound`, `ChatStyle`, `ChatFeed`, `ChatTester` and their setting rows.
