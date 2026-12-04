# Spec: Config Menu Search

Status: agreed. Iterations 1 and 2 done; 3 built, to be checked.

A search button in the config menu's title bar. It swaps the title for a search box,
which shows only the matching settings and hides the tabs without any. See also
[ConfigMenu.md](ConfigMenu.md).

```
closed │ ⚙ Chat 1 - Properties           [🔍][X] │

open   │ [ bold                      [x] ][🔍][X] │  search box in the title's place
       ├──────────────────────────────────────────┤
       │ [Message content]                        │  only tabs with matches
       ├──────────────────────────────────────────┤
       │ Name font                                │  group title stays
       │ ↺  Bold  [on]                            │
       │ ──────────────────────────────────────   │
       │ Message font                             │
       │ ↺  Bold  [on]                            │
```

## Title bar

| Case | Result |
|---|---|
| Search button | Left of `X`, same look, `magnifying-glass` icon, tooltip `Search`; stays lit while searching |
| Click it | The box replaces the title, beside the cog, and is focused |
| Click it again | The box closes, the title returns, the filter is cleared |
| Dragging the menu while searching | By the bar's free space, not by the box |
| Title bar's height | Always that of the search box, so opening it moves nothing; one-page menus too |
| Other floating panels | No search button |

## What matches

"Category" means a group's title, such as `Name font` or `Typewriter`.

| Search text matches | Shown |
|---|---|
| A setting's name | That setting, under its group title |
| A group title | The whole group |
| A button's text | That button |

| Rule | Choice |
|---|---|
| Comparison | Part of the text, ignoring capitals |
| Several words | All must appear, in the group title and setting name together: `name bold` finds `Bold` in `Name font` |
| Spelling | `color` and `colour` count as the same |
| Spaces around the text | Ignored |
| Empty box | Everything, as without search |
| Not searched | Tab names, tooltips, values, the choices of a setting |

## Behaviour

| Case | Result |
|---|---|
| Typing | Filters at once |
| Tab without matches | Its button is hidden |
| Open tab loses its matches | The first tab with matches opens |
| Open tab keeps matches | Stays open |
| No matches anywhere | No tab buttons; `Nothing found` in the page's place |
| Box cleared or closed | All tabs back; the open tab stays open |
| Groups without matches | Hidden, with their separator |
| Scrolling | Back to the top when the text changes |
| Pop-in animation | Not replayed while typing; still on selecting a tab |
| Menu size | Unchanged |
| One-page menus | No search button, and no `Ctrl+F` |
| `Esc` in the box | Closes the search, as the button does. A next `Esc` closes the menu |
| Menu opens | Title shown, search closed |
| `Ctrl+F` | Opens the search, or focuses its box |
| Menu reopens | The search text is not remembered |
| Changing a found setting | As now: live, undo, reset |

## Structure

| Piece | Job |
|---|---|
| `LineEdit` | Built in, with its clear button and `Search settings` as placeholder |
| `SettingSearch` | New: whether a group title and setting name match a text |
| `ConfigPage` | Becomes a class: builds the page as now, filters it, says whether anything matched |
| `ConfigTabBar` | New, from `ConfigMenu.AddTabs`: buttons and pages, hiding and switching |
| `FloatingPanel` | Lets a subclass add a button left of `X` and swap the title for a control |
| `ConfigSearch` | New: the box, `Nothing found`, and passing the text on |
| `ConfigMenu` | Adds the button and box; `Ctrl+F` |
| `icons/` | `magnifying-glass.svg`, from Font Awesome Free |
| `theme.tres` | Looks of the box, if the text boxes' look doesn't already fit |

Rows are hidden, not rebuilt, so no widget needs changes.

## Iterations

| # | Build | Check |
|---|---|---|
| 1 | Search button and box; filter rows and groups of the open page | Opens focused; `bold`, `typewriter`, `name bold` and `color` on chat; closing restores |
| 2 | Hide tabs, switch to one with matches, `Nothing found` | Never an empty or hidden tab open |
| ➡️ 3 | `Esc`, `Ctrl+F`, scrolling, theme | `Esc` twice ends at a closed menu; matches the menu's look |

## Decided

| Question | Answer |
|---|---|
| Tab names as categories? | No: group titles only |
| The `Widget` tab repeats settings of other tabs | Treated like any tab |
| Groups without a title | Only found by setting name |

## Not included

Fuzzy matching, highlighting the matched text, searching across widgets.
