# Spec: Chat Customization

Status: iterations 1 to 9 done. Open questions remain.

Make chat highly customizable: how messages enter and leave, how their text looks and
moves, how long they stay, and a background behind them all. Builds on
[ChatWidget.md](ChatWidget.md) and [ConfigMenu.md](ConfigMenu.md).

```
            enter                  stay                    leave
message ──> grow, slide, fade ──> typewriter, bobbing ──> shrink, slide, fade ──> gone
                                  time-to-live runs        (time up, or no room)
```

All settings are per chat widget, saved in `layout.cfg`, copied by `Duplicate` and can
be undone. The defaults look like chat does today.

## Test message button

Built first, so everything after it can be tried without waiting for chat.

| Topic    | Behaviour                                                    |
|----------|--------------------------------------------------------------|
| Label    | `Send test message`                                          |
| Where    | The `Test` tab, the last one                                 |
| Sends to | This widget only                                             |
| Message  | Made up: random name, colour, role and length                |
| After    | Behaves as a real message; not saved, nothing to undo        |

### Automatic test messages

A slider under that button: `Test message every X seconds`, 0 (off, the default) to 10 s.
Not saved and nothing to undo; it keeps sending outside edit mode.

## Settings

"Transparency" is as elsewhere: 0 is solid, 1 is invisible.

### Enter and leave

Two groups with the same rows, set separately.

| Setting        | Values                                | Default |
|----------------|---------------------------------------|---------|
| Grow: speed    | 0 (off) to 40                         | 0       |
| Slide: from    | None, Left, Right, Top, Bottom        | None    |
| Slide: distance | 0 to 1000 px                         | 200     |
| Slide: speed   | 1 to 40                               | 15      |
| Fade: speed    | 0 (off) to 40                         | 0       |

- Higher speed arrives sooner. Each part has its own, using `SmoothValue`.
- Growing starts from nothing; leaving shrinks to nothing.
- Leave's side is labelled `Slide to`: where the card goes.
- Time-to-live and leave settings apply to every message not yet leaving. Time-to-live
  counts from arrival, so lowering it can make old messages leave at once.
- Enter settings apply from the next message.
- A leaving card keeps its place until gone, so above a full chat it can pass the top edge.

### Message card

| Setting      | Values  | Default   |
|--------------|---------|-----------|
| Colour       | Hex     | `#1F1F21` |
| Transparency | 0 to 1  | 0.15      |

Name colours stay readable against the chosen colour, not the fixed one as now.

### Text

| Setting          | Values                         | Default |
|------------------|--------------------------------|---------|
| Name position    | Beside, Above                  | Above   |
| Role icon        | On, off                        | On      |
| Typewriter speed | 0 (off) to 100 letters a second | 0      |
| Letters not yet typed | Hidden, Random letters, Binary (0/1) | Hidden |
| Bob height       | 0 (off) to 20 px               | 0       |
| Bob speed        | 1 to 20; a hop takes 1 / speed seconds | 4 |
| Bob delay        | 0 to 0.5 s between letters     | 0.04 s  |
| Highlights       | One `word #RRGGBB` per line    | Empty   |

```
Above                      Beside
┌───────────────── ★ ┐     ┌────────────────────── ★ ┐
│ SOMEONE            │     │ SOMEONE hello there, a  │
│ hello there        │     │ long line wraps like so │
└────────────────────┘     └─────────────────────────┘
```

| Topic             | Behaviour                                                  |
|-------------------|------------------------------------------------------------|
| Bobbing           | Each letter hops once, one after the other                 |
| With typewriter   | Each letter hops as it appears; bob delay is not used      |
| Name              | Never typed or bobbing, also when beside                   |
| Changed settings  | Apply from the next message                                |
| Decoding          | Random or binary: all text shows, made-up letters turn real at typewriter speed; needs a speed above 0 |
| Card height       | Full from the start; typing does not resize it             |
| Highlight match   | Whole words, any capitals; message text only               |
| Bad highlight line | Skipped, with a warning in the log                        |

### Fonts

Two groups with the same rows, `Name font` and `Message font`, set separately.

| Setting | Values  | Name default | Message default |
|---------|---------|--------------|-----------------|
| Size    | 8 to 72 | 14           | 20              |
| Bold    | On, off | On           | On              |
| Italic  | On, off | Off          | Off             |

- `Name font` also has `Capitals`: `All caps` (default) or `Original`, as the user writes it.
- Cards on screen update too, and wrap and resize to fit.
- Bold and italic are made from the default font with `FontVariation`, built into Godot.

### Flow

| Setting      | Values                  | Default | Note                                 |
|--------------|-------------------------|---------|--------------------------------------|
| Time-to-live | 0 (forever) to 600 s    | 0       | The newest message leaves too        |
| Scrolling    | Instant, Smooth         | Instant | How older cards move up or close gaps |
| Leaving cards | Move along, Stay in place | Move along | Staying ones are not pushed, so only the leave animation moves them |
| Max messages | 1 to 100                | 20      | Exists, but has no row yet           |

A card that leaves for lack of room plays the leave animation too.

### Chat background

One box behind all cards, as big as the widget. Its settings leave the cards alone.

| Setting      | Values | Default       |
|--------------|--------|---------------|
| Colour       | Hex    | `#FFFFFF`     |
| Transparency | 0 to 1 | 1 (invisible) |
| Dim          | 0 to 1 | 0             |

## Config menu

| Tab             | Groups, in order                                                     |
|-----------------|----------------------------------------------------------------------|
| Panel           | Channel, flow (max messages, scrolling), background (colour, transparency, dim) |
| Message card    | Colour and transparency, time-to-live, enter, leave                  |
| Message content | Name placement, role icon, name font, message font, typewriter, bobbing, highlights |
| All             | The whole widget: size (scale, width, height), effects (transparency, dim) |
| Test            | Send test message, automatic test messages |

| New row kind | Control                                            |
|--------------|----------------------------------------------------|
| Choice       | Reset, then our `ToggleButton`s as radio buttons, dot on the left: side by side, wrapping to the next line |
| On/off       | Reset, then Godot's `CheckBox`: `On` pulses purple, `Off` is grey; animated as `ToggleButton` |
| Colour       | Text box for hex, with a swatch; a picker later    |
| Button       | Godot's `Button`, for the test message             |

## Structure

| Piece               | Job                                                    |
|---------------------|--------------------------------------------------------|
| `ChatStyle`         | All settings of one widget; load and save              |
| `ChatTabs`          | The config menu pages                                  |
| `ChatMotion`        | The settings of entering or leaving                    |
| `ChatMotionRows`    | Their rows in the config menu                          |
| `ChatMotionRun`     | One card entering or leaving                           |
| `ChatCardMotion`    | Enter and leave, on the `ChatCard`                     |
| `ChatEntry`         | Time-to-live, smooth scrolling, frees itself once gone |
| `ChatText`          | Name placement, highlights, typewriter                 |
| `ChatFont`          | Builds a font from bold and italic                     |
| `BobEffect`         | A `RichTextEffect`, built into Godot                   |
| `HighlightRules`    | Reads the highlight lines and finds the words          |
| `EditHistory`       | One method that undoes any chat setting                |

- Typewriter uses `RichTextLabel.VisibleCharacters`.
- Highlights use `PushColor` and `AddText`, so viewers' text is still never BBCode.

## Iterations

| #    | Build | Check |
|------|-------|-------|
| 1    | Button row and `Send test message`, in the current menu | Each press adds one; long ones wrap; all roles appear |
| 2    | `ChatStyle`, real tabs with the existing rows; white background with transparency and dim | Saved, duplicated, undone; test button reachable |
| 3    | Colour row; card and background colours (and card transparency) | Hex and transparency; names readable |
| 4    | Choice row; name position, role icon on/off | Both layouts; wraps and flips |
| 5    | Name and message font: size, bold, italic | Each alone; both separately; long messages wrap |
| 6    | Enter animation | Each part alone and together |
| 7    | Time-to-live and leave animation | Leaves on time and when full |
| 8    | Smooth scrolling | No jumps, also with many messages |
| 9    | Typewriter and bobbing | Alone and together |
| ➡️ 10 | Highlights | Matching words coloured |

## Open questions

| Question                                          | Suggestion                                   |
|---------------------------------------------------|----------------------------------------------|
| Settings change: do cards on screen update?       | Looks yes; animations from the next message  |
| Should the card's colour itself animate on enter and leave? | No: one colour; fading covers transparency |
| Speed, or duration in seconds?                    | Speed, as you wrote and as `SmoothValue` works |
| Bobbing and typewriter for the name too?          | Message text only                            |
| Where is the role icon with the name beside?      | Top right, as now                            |
| Highlight whole words, or also parts of words?    | Whole words                                  |
| Presets to switch a whole style at once?          | Later                                        |

## Not included

- Emotes, deletions and bans
- Choosing other typefaces
- Settings per role or per user
