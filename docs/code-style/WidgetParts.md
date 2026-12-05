# Widget Parts

Reusable parts that widgets share. Live in `frontend/widgets/<part>/`.

## Looping letter animations (`text-animation/`)

| Piece                | Job                                                              |
|----------------------|------------------------------------------------------------------|
| `TextAnimation`      | Settings of all effects, each with its own switch; load and save |
| `LetterEffect`       | Base of an effect: own `Age`, adds to `Offset` / `Transform`     |
| `HopEffect` etc.     | One effect each                                                  |
| `StyledLabel`        | Label that wraps its text in the effects; `SetLabelText`         |
| `TextAnimationRows`  | The config rows, for any widget                                  |

Use it in a widget:

1. Keep a `TextAnimation`; call its `Load` and `Save` from the widget's.
2. Show text with `new StyledLabel(animation)` and `SetLabelText`.
3. Add `TextAnimationRows.Create(widget, actions, animation)` to a config tab.

Try it: `Add widget` > `Test` > `Letter animation test` (`frontend/widgets/test/`).

### Add an effect

| Step | Do                                                                                  |
|------|-------------------------------------------------------------------------------------|
| 1    | `TextAnimation`: a switch and numbers, with defaults, `Load` and `Save`             |
| 2    | A `LetterEffect` subclass: `Apply` returns early when off, else adds to `Offset` or calls `Transform` |
| 3    | `StyledLabel`: add it to `_effects`                                                 |
| 4    | `TextAnimationRows`: a `ConfigGroup`, with tooltips                                 |

Rules:

- Add to `Offset` and `Transform`, never replace: effects combine.
- Time comes from `Age`, which the label owns, so new text doesn't restart effects.
- Keep `ClipContents` off on the label, or hops are cut off.
