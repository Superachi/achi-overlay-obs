# Spec: Info Button

Status: iteration 1 built, not yet checked in the game.

An info button on the right of the top bar opens a modal that says who made the app, how Claude was used and credits the icons. Builds on [TopBar.md](TopBar.md) and [Modal.md](Modal.md).

```
┌─────────────────────────────────────────────────────────┐
│ [View ▾] [Edit mode]  [i About] [⟳ Restart] [↓] [_] [X] │
└─────────────────────────────────────────────────────────┘
```

## Modal

```
┌──────────────────────────────────────┐
│ About                            [X] │
├──────────────────────────────────────┤
│ This app is designed, developed and  │
│ tested by Achi.                      │
│                                      │
│ I've used Claude to iterate on the   │
│ code and features, and to help write │
│ specifications.                      │
│                                      │
│ Icons by Font Awesome Free           │
│ (fontawesome.com), licensed under    │
│ CC BY 4.0, recoloured and resized.   │
│                                      │
│               [OK]                   │
└──────────────────────────────────────┘
```

## Choices

| Topic    | Choice                                                         |
|----------|----------------------------------------------------------------|
| Button   | `ActionButton`, icon and the text `About`, tooltip `About this app`            |
| Place    | First of the right-hand buttons, away from `X`                 |
| Icon     | Font Awesome Free `circle-info`, white, 16 px high, as in [Styling.md](Styling.md) |
| Modal    | The existing `Modal`; closes with `OK`, `X` or Escape          |
| Platform | Shown everywhere                                               |
| Code     | `frontend/ui/topbar/AboutModal.cs`, as `TopBarContent.cs` is already over 100 lines |

The restart button gets the text `Restart` and the tooltip `Restart or rebuild the app`.

## Iterations

| # | Build                 | Check                                                  |
|---|-----------------------|--------------------------------------------------------|
| 1 | Info button and modal | Button sits right; modal shows the text and closes all three ways |

## Not included

- Version number, clickable links
