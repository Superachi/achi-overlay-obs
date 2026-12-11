# Dialogue widget

Chat one message at a time in a box (type `dialogue`, [spec #42](https://github.com/Superachi/achi-overlay-obs/issues/42)). Code: `frontend/widgets/dialogue/`.

## Flow

```mermaid
flowchart LR
    chat[Chat source or Test tab] --> queue[DialogueQueue]
    queue -- full --> dropped[Oldest skipped, logged]
    queue -- next --> card[ChatCard in DialogueBox]
    card -- time up and typed --> queue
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
| `RemainingBadge`, `RemainingBadgeStyle` | The messages remaining, in a card's `Badge` slot |
| `DialogueWidget.Start`, `AvatarStyle`, `AvatarView` | The held message and its wait; the avatar's settings and picture (see Avatar) |

## Behaviour

| When | Then |
|---|---|
| Hidden or deleted | Messages wait (up to `Max queue`), nothing plays |
| `Hide when empty` on | The box leaves when no message is left, with the last one still in it. Edit mode keeps the box, empty |
| Restart, copy, loading a layout | The queue starts empty: it is not saved |

## Sounds and badge

| Thing | Rule |
|---|---|
| First message sound | A message that arrives while none is shown or waiting, at least `Play after X seconds` after the last one ended |
| Every message sound | Each message as it appears, the first too |
| Badge `X` | Messages waiting; hidden at 0 |
| Badge `X of Y` | Waiting, out of all since the box last had nothing to show. Skipped ones don't count |

## Avatar

Spec: [#89](https://github.com/Superachi/achi-overlay-obs/issues/89). Needs a Twitch login; without one, messages show without it.

| Step | What happens |
|---|---|
| Queued | Nothing yet. While the widget is drawn and `Show avatar` is on, every waiting message asks `AvatarCache` for its sender |
| Its turn | The message leaves the queue and waits at most `MaxAvatarWait` (1 s) while its avatar loads. The box waits too, so both appear together |
| Starts | The avatar goes in the card if it is ready, else the message shows without one for good |
| Follows another | No wait: the next message starts at once, with or without its avatar |

| Rule | Detail |
|---|---|
| Test messages | Without an avatar, so a real sender's can't carry over. The right-click entry `Send test message with avatar` sends one with a flat white square, also without a Twitch login |
| Positions | `Left`, `Right`, `Above`, `Below` of name and text; `Left of name`, `Right of name` on the name's line, which grows to the avatar's height. With the name beside the text, the name positions are not offered; a saved one shows as `Left` and returns when the name is above again |
| Flip | `Left` and `Right` swap, also those of the name |
| Live | Show, position, size, spacing and roundness change the message on screen |
| Memory | Pictures are in memory only, the last 100 senders, at 150 px |

## Next message motion

`Box` tab, `Next message motion`: `Hop`, `Bulge`, `Wobble`, `Wiggle` or `Shake`, played once as a message takes another's place. `None` (the start) keeps the box still.

| Rule | Detail |
|---|---|
| Which messages | Only one that takes another's place. The first of a run has the enter motion, if one is set |
| When | As the message shows, after its layout, so not a frame earlier |
| What moves | The whole box and its message, around the middle of the message's frame |
| Settings | `Strength` (1 is usual, 0.25 to 3) and `Duration` (0.4 s to start, 0.05 to 5). A change counts from the next message |
| Overlap | A new message while one plays starts it over, from rest |

## Config menu

| Tab | Holds |
|---|---|
| Dialogue | Channel, time on screen, queue |
| Box | Box and padding, enter and leave motion |
| Text | Name position, fonts, emotes, highlights |
| Typing | Typewriter, bobbing |
| Avatar | Show, position, size, spacing, roundness |
| Badges | Role icon, remaining messages |
| Sounds | First message, every message, typing |
| Widget, Test | Size and effects; made-up messages |

## Extending

| To change | Edit |
|---|---|
| The look | `DialogueWidget.Style` is a `ChatStyle`: the config menu reuses the chat's `ChatContentTab` and `ChatCardTab` rows. A new chat setting needs adding to `DialogueTabs` only if it is a new group or row of its own there |
| The timing | `DialogueTiming`, `DialogueSettings`, `DialogueTabs` |
| What gets queued, such as skipping commands | `DialogueWidget.Receive` |

Shared with the chat widget: `ChatCard`, `ChatCardMotion`, `ChatSound`, `ChatStyle`, `ChatFeed`, `ChatTester` and their setting rows.
