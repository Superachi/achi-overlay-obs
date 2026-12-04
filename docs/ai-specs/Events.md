# Spec: Events and Stats

Status: draft, for later. Not agreed, nothing built.

"When X happens, do Y", wired up inside the app. Stats are numbers you define
yourself; rules change them and react to them.

```
Button widget ──press──> Rule 1 ──add 1──> stat "clicks"
                                              │ reaches 10
                                              v
                                           Rule 2 ──add 1──> stat "rounds"
                                                  └─set 0──> "clicks"   (so it repeats)
```

## Pieces

| Piece | What it is                                    | Examples                           |
|-------|-----------------------------------------------|------------------------------------|
| Event | A moment something happens                    | Button pressed, custom event       |
| Stat  | A named number that keeps its value           | `clicks`, `rounds`                 |
| Rule  | **When** a trigger, **do** one or more actions | When `clicks` ≥ 10, add 1 to `rounds` |

## Rules

| Trigger (When)  | Settings                 | Fires                              |
|-----------------|--------------------------|------------------------------------|
| Event happens   | Which event              | Each time                          |
| Stat condition  | Stat, `≥` `≤` `=`, number | See Repeat                        |

| Action (Do)    | Settings                |
|----------------|-------------------------|
| Change stat    | Stat, add or set, number |
| Emit event     | A custom event          |
| Write to log   | Text                    |

- A rule has one trigger and any number of actions, run top to bottom.
- A rule can be switched off without deleting it.

## Not spamming

| Repeat (stat condition only) | Fires                                                    |
|------------------------------|----------------------------------------------------------|
| Once (default)               | When the condition becomes true; again only after it was false |
| Every change                 | On every change of the stat while true                   |

| Topic    | Behaviour                                                              |
|----------|------------------------------------------------------------------------|
| Cooldown | Any rule: seconds in which it won't fire again. Default 0. Skipped firings are dropped, not queued |
| Already true | At startup, or when a rule is made or edited, it does not fire      |
| Loops    | Rules that trigger each other stop after 16 steps, with an error in the log |
| Order    | One at a time, in the order of the list; a chain finishes within the same frame |

## Stats

| Setting     | Default | Meaning                                         |
|-------------|---------|-------------------------------------------------|
| Name        | `stat`  | Unique; can be renamed without breaking rules   |
| Start value | 0       | Used when added and on reset                    |
| Keep value  | Off     | On: the value survives a restart                |

Whole numbers only.

## Button widget

| Topic        | Behaviour                                                   |
|--------------|-------------------------------------------------------------|
| Add          | `Add widget` > `Button`; type `button`                      |
| Settings     | Label, width, height                                        |
| Click        | Raises "<label> pressed". It does nothing without a rule    |
| Edit mode    | Selected and moved as any widget; clicking does not press   |
| On stream    | Viewers see it, as every widget                             |

## Rules panel

A new `Rules` button in the top bar opens a floating panel with two tabs.

```
┌ Stats ── Rules ───────────────────────────┐   ┌ Stats ── Rules ───────────────────────────┐
│ clicks      7    [reset]            [🗑]  │   │ [on] When [clicks] [≥] [10]          [🗑] │
│   start 0        keep value [off]         │   │      repeat [once]   cooldown [0] s       │
│ rounds      2    [reset]            [🗑]  │   │      Do   [add]  [1] to [rounds]          │
│   start 0        keep value [on]          │   │      Do   [set]  [clicks] to [0]          │
│ [+ Add stat]                              │   │      [+ Add action]                       │
└───────────────────────────────────────────┘   │ [+ Add rule]                              │
                                                └───────────────────────────────────────────┘
```

| Topic         | Behaviour                                                       |
|---------------|-----------------------------------------------------------------|
| Look          | As [ConfigPanels.md](../code-style/ConfigPanels.md), tabbed size |
| Values        | Update live                                                     |
| Custom events | Typed as a new name in an `Emit event` action; listed in dropdowns while used |
| Deleted item  | A rule pointing at a deleted stat or button is marked and does not run |
| Edit mode     | The panel works with it on or off                               |

## Code

| Piece                    | Where                 | Job                                     |
|--------------------------|-----------------------|-----------------------------------------|
| `Stat`, `Rule`, triggers, actions | `backend/events/` | Data                           |
| `RuleEngine`             | `backend/events/`     | Takes events and changes, runs rules; made by `Main` |
| Loading and saving       | `backend/events/`     | `ConfigFile`                            |
| `ButtonWidget`           | `frontend/widgets/`   | Tells the engine it was pressed         |
| Panel                    | `frontend/ui/rules/`  | Edits stats and rules                   |

| File             | Holds                | Written                              |
|------------------|----------------------|--------------------------------------|
| `user://rules.cfg` | Stats and rules    | On each edit                         |
| `user://stats.cfg` | Kept values        | At most once a second, and on exit   |

Rules refer to stats and buttons by id (`stat_1`, `button_1`), not by name.

New triggers and actions are one class each, so later additions don't change the engine.

## Later: chat avatars

Not built now; this shows the design has room.

| Addition                 | Kind    | Note                                       |
|--------------------------|---------|--------------------------------------------|
| Chat message (contains X) | Event  | Carries user and text along the chain      |
| Avatar hops, shows text  | Action  | Uses the carried user and text             |
| Play sound               | Action  | See [Audio.md](Audio.md)                   |
| Stat drives a property   | Link    | See [DrivenProperties.md](DrivenProperties.md) |

## Iterations

| #    | Build                                                      | Check                                  |
|------|------------------------------------------------------------|----------------------------------------|
| ➡️ 1 | Engine, stats and rules, loaded from a hand-written `rules.cfg`; button widget | Presses count up in the log |
| 2    | Stat condition, repeat, cooldown, loop limit               | At 10 `rounds` goes up once, not again |
| 3    | Panel, Stats tab                                           | Add, rename, reset; values update live |
| 4    | Panel, Rules tab                                           | The example at the top, built in the app |
| 5    | Keep value                                                 | Kept stats survive a restart           |

## Not included

- Several conditions in one rule (and/or)
- Using one stat's value in another's calculation, decimals
- Timers, rates such as messages per minute
- Undo for stat and rule edits
- A node graph view
- Showing a stat's value on the overlay

## Open questions

| Question                              | Suggestion                          |
|---------------------------------------|-------------------------------------|
| Show a stat on stream?                | Next spec: a stat widget            |
| Should rules be undoable with Ctrl+Z? | Not at first                        |
| Is a deleted rule asked to confirm?   | Yes, a modal, since there is no undo |
