# Development process

From idea to merge, with what you see at every step and decision.

🟢 works today · 🔜 planned (the issue number says where). Examples of planned parts show the intended look, not real output.

## At a glance

```mermaid
flowchart TD
  I[1 Idea] --> S{2 Size?}
  S -->|fix| B
  S -->|small| SP[3 Short spec] --> GO
  S -->|full| FS[3 Full spec] --> R[4 Spec review] --> GO{{5 Your go}}
  GO --> B[6 Build] --> PR[7 Pull request] --> C[8 Checks] --> CR[9 Code review] --> A[10 Acceptance tests] --> REP[11 Report] --> M{{12 Your merge}} --> REL[13 Release]
  C -->|red| B
  CR -->|you pick fixes| B
  A -->|fail| B
```

You decide three things: **go** (5), **which review findings to fix** (9) and **merge** (12). Otherwise you hear from Claude only for the [exceptions](#exceptions).

## 1. Idea 🟢

> Double-clicking a widget should open its properties.

A message starting `Q:` is a question: it gets an answer, nothing is changed.

## 2. Size 🟢

| Size | Example | Next |
|---|---|---|
| Fix | "Undo doesn't move the widget back" | Straight to build |
| Small | Double-click opens the existing properties menu | Short spec |
| Full | A new widget; anything touching saved data, login, network, CI or hooks | Full spec |

When it grows: *"This was `small`, but it needs a new saved setting. Making it a full spec."*

## 3. Spec 🟢

A GitHub issue on the board, status **Backlog**.

**Short spec**, the whole body:

> **Branch:** `feature/double-click-properties`
>
> In edit mode, double-clicking a widget opens its properties menu.
>
> **Defaults:** locked widgets don't open. An open menu stays as it is. The second click never drags.
>
> | Do | You should see |
> |---|---|
> | Double-click a widget | It is selected and its properties open |
> | Double-click a locked widget or empty space | No menu |
> | Edit mode off, double-click a sound button | The button works as before |

**Full spec**, in this order: branch · summary · open questions · defaults · iterations · testing · technical details. See [#68](https://github.com/Superachi/achi-overlay-obs/issues/68).

**Question or default?**

| Choice | Becomes |
|---|---|
| "Your release script pushes to `main`. May admins bypass the protection?" | Open question: a real trade-off |
| "A locked widget doesn't open on double-click" | Default: obvious, and you can overrule it |
| "Log the double-click at Debug" | Technical details: you won't notice |

Length limits are rejected by a hook 🔜 [#75](https://github.com/Superachi/achi-overlay-obs/issues/75):

```
Spec rejected: 5 open questions (max 3). Turn the rest into defaults.
```

## 4. Spec review 🟢

Full specs only, by an agent that didn't write it.

| Outcome | What you see |
|---|---|
| Wrong name or path | Fixed in the spec, silently |
| Nothing needs you | No comment |
| Something needs you | One short comment, and the question in the spec |

> **Spec review:** one item needs you: the test GIF (see *Open questions*).

## 5. Your go 🟢

| You say | Result |
|---|---|
| `build <issue URL>` | Status **Ready**, then **In progress** |
| An answer to an open question | The question leaves the spec; the answer is worked in |
| "Change X" | The spec is updated; still **Backlog** |
| Nothing | Nothing is built |

## 6. Build 🟢

One branch per spec. The iterations table shows where it is:

| # | Build | Check |
|---|---|---|
| 1 | Scripts and separate data | Cases 1-4 |
| ➡️ 2 | Twitch off | Cases 5-6 |

Hooks 🔜 [#75](https://github.com/Superachi/achi-overlay-obs/issues/75):

| Situation | What happens |
|---|---|
| Claude stops on a broken build | `Not done: build failed, EditMode.cs(212): CS0103.` It goes back to fix |
| Still red after 3 tries | It stops and tells you it is red |
| It wants to edit a check or an existing test | Permission prompt: `Changes .github/workflows/checks.yml, a quality check. Allow?` |
| It tries to push to `main` | `Refused: changes reach main through a pull request.` |

## 7. Pull request 🟢

Status **In review**.

```
Closes #<issue>
Size: small

- Double-click opens the properties menu (EditMode)
- Watch: the second press no longer starts a drag
```

## 8. Checks 🔜 [#74](https://github.com/Superachi/achi-overlay-obs/issues/74)

| Check | Red example |
|---|---|
| `build` | `EditMode.cs(212): warning CS0168: variable declared but never used` |
| `format` | `EditMode.cs(40,1): whitespace` |
| `rules` | `NewThing.cs: 251 lines (new files: max 200)` |
| `tests` | `StreamEventParserTests.Raid: expected 12, got 0` |

| State | Meaning |
|---|---|
| All green | Goes on to review |
| Any red | Claude fixes it; with protection on, only you can merge, by choosing to bypass 🔜 [#76](https://github.com/Superachi/achi-overlay-obs/issues/76) |
| Size warning | `Marked small, but changes CI files.` Doesn't block; you judge |

## 9. Code review 🟢

A new agent reads the spec and the changes. The result goes to you and to the issue.

> **Verdict:** ready, one low finding.
>
> | # | Severity | What you'd notice | Confidence | Suggested fix |
> |---|----------|-------------------|------------|---------------|
> | 1 | Low | A quick click-then-drag doesn't move the widget | High | Open the menu on release |

| You say | Result |
|---|---|
| "Fix 1" | Fixed, and the same comment says so |
| "Leave it" | Stays listed as open |

## 10. Acceptance tests

🟢 Today Claude runs what it can and reports the rest as not tested.

| Case | Result | Evidence |
|---|---|---|
| Double-click a widget | ✅ Pass: menu opened | `1-menu.png` |
| Double-click a locked widget | ❌ Fail: menu opened | `2-locked.png` |
| Works in the released build | ⏭️ Not tested: needs a release | |

🔜 With [#68](https://github.com/Superachi/achi-overlay-obs/issues/68)–[#71](https://github.com/Superachi/achi-overlay-obs/issues/71) these run in a sandbox from a step file, never on your data. The format is illustrative:

```json
[
  { "add": "clock" },
  { "edit_mode": false },
  { "wait": 1 },
  { "screenshot": "clock" },
  { "expect_log": { "category": "Edit", "text": "Added" } }
]
```

## 11. Report 🔜 [#77](https://github.com/Superachi/achi-overlay-obs/issues/77)

One comment on the pull request, updated in place.

**Ready**

```
✅ build  ✅ format  ✅ rules  ✅ tests 42/42
Tests changed: none
Acceptance: 4 pass, 1 not tested (needs a release)
```

**Not ready**

```
❌ tests 41/42: StreamEventParserTests.Raid
✅ build  ✅ format  ✅ rules
Tests changed: 1 (StreamEventParserTests: assertion removed)
Checks changed: .github/workflows/checks.yml
Acceptance: stale, code changed after the run
```

## 12. Your merge 🟢

> **Ready.** [PR] · review: 1 low finding, left open · check yourself: the released build.

| You say | Result |
|---|---|
| "Merge" | Merge commit `Merge feature/<name>: what it does (#<issue>)`; issue closes, **Done** |
| "Change X" | Back to build; checks, review and tests run again for what changed |
| Nothing | Stays open. Claude never merges on its own |

## 13. Release 🟢

You run it: see [Releasing](Releasing.md).

## Exceptions

When you are interrupted between go and merge:

| Why | Looks like |
|---|---|
| A question came up while building | "The spec says X, the code does Y. Which?" |
| A change to the checks 🔜 | A permission prompt with the reason |
| Stuck on red 🔜 | "Build still fails after 3 tries: …" |
| A step can't run | "The app won't start, so acceptance tests didn't run" |

## What is a hard check?

| Kind | Examples | Can Claude skip it? |
|---|---|---|
| Instructions 🟢 | `CLAUDE.md`, this page | Yes, by mistake |
| Hooks 🔜 | Finish gate, ask-first, spec limits | Not by accident; shell commands can work around some |
| GitHub 🔜 | Checks and protected `main` | Your admin bypass stays, so releasing works ([#76](https://github.com/Superachi/achi-overlay-obs/issues/76)). Claude uses your login: only the hooks stop it getting past |
| You 🟢 | Go and merge | No |

## Build order

1. [#72](https://github.com/Superachi/achi-overlay-obs/issues/72) unit tests
2. [#74](https://github.com/Superachi/achi-overlay-obs/issues/74) PR checks
3. [#75](https://github.com/Superachi/achi-overlay-obs/issues/75) hooks, then [#76](https://github.com/Superachi/achi-overlay-obs/issues/76) protect `main`
4. [#68](https://github.com/Superachi/achi-overlay-obs/issues/68) sandbox, [#69](https://github.com/Superachi/achi-overlay-obs/issues/69) steps, [#70](https://github.com/Superachi/achi-overlay-obs/issues/70) evidence
5. [#77](https://github.com/Superachi/achi-overlay-obs/issues/77) report, [#71](https://github.com/Superachi/achi-overlay-obs/issues/71) fake Twitch
