**Branch:** `claude/adoring-galileo-dwo4ja`

# Memory and node lifecycle audit

Findings from reading the whole C# codebase (about 14k lines). Written so it can become a spec issue.

**Method:** static reading only. Nothing was run or profiled, so every "impact" below is reasoned, not measured. Iteration 1 measures first.

## Summary

- **No classic leak found.** Nothing makes memory grow without limit during normal use.
- **Event subscriptions are handled well.** Every subscription to a longer-lived object is undone in `_ExitTree` (`Log.Added`, `Window.FilesDropped` ×3, `TopBar`).
- **Memory is held longer than needed, in three places:**
  1. Deleted widgets are never freed during a session.
  2. Every image widget decodes its own copy of the picture.
  3. Several small caches and helper objects are never trimmed.
- **Per-frame allocations** (LINQ in `_Process`) cause garbage, not leaks.
- **Latent bug:** a chat widget that is ever freed would crash the chat source (see M4).

## Open questions

| # | Question |
|---|----------|
| 1 | Is a restart per stream acceptable, or does the overlay run for days? This sets how much M1 matters. |
| 2 | How many GIF or large image widgets do you use at once? Sets the priority of M2. |
| 3 | Should a deleted widget keep running (chat, sounds), or go fully idle? |

## Iterations

| #    | Build | Check |
|------|-------|-------|
| ➡️ 1 | Measure: add a debug readout of node count, orphan nodes, static and video memory, plus a repro script | Numbers recorded before and after each scenario below |
| 2    | Free the weight of deleted widgets (M1, M5) | Delete 10 GIFs: memory drops. Undo brings them back |
| 3    | Share decoded images between widgets, decode once on drop (M2) | Duplicate a GIF 10 times: memory barely grows |
| 4    | Safe chat subscription (M4) and cache housekeeping (M6, M7, M8) | Free a chat widget in a test: no errors |
| 5    | Cut per-frame allocations (G1) | GC pauses and allocations per frame drop in the readout |

## Testing

| After | What to do | What you should see |
|-------|-----------|---------------------|
| 1 | Start, open edit mode, note the readout. Drop a 50 MB GIF, delete it, undo, redo ×10. | Baseline numbers, and whether they climb |
| 2 | Delete several image widgets and a chat widget | Memory falls; chat stops making cards while deleted |
| 3 | Duplicate an image widget 10 times | Memory about the same as one |
| 4 | Duplicate, undo and redo a chat widget 20 times | One message appears once per widget, never twice |
| 5 | Leave chat running with 3 chat widgets for 10 minutes | Flat allocation graph |

<details><summary>Technical details</summary>

## How nodes are created and removed today

| Pattern | Where | Verdict |
|---------|-------|---------|
| `new X()` in a constructor, added in `_Ready` or the constructor | Almost everywhere (352 `new`, 182 `AddChild`) | Fine. The parent owns the child and frees it with itself |
| `QueueFree` when done | Panels, modals, selection boxes, chat entries, `LinkLine`, menus (16 calls) | Fine. All ends are reachable |
| Fade out, then free on `Transition.Hidden` | `FloatingPanel`, `Modal` | Fine |
| `Free()` on a node that never entered the tree | `ImageDropHandler`, `ImageFileProperty` (probe image) | Correct, but wasteful (see M2) |
| `UndoRedo.Free()` in `NotificationPredelete` | `EditHistory` | Correct. `UndoRedo` is not ref-counted |
| `Predelete` frees sibling submenus | `PopupList` | Correct |
| **Soft delete**: only a flag, node stays | `OverlayWidget.Deleted` | The main cause of held memory (M1) |

`RefCounted` objects (`Image`, `ImageTexture`, `FontVariation`, `StyleBoxFlat`, `SpriteFrames`, `SoundSettings`, `Tween`) free themselves. The risk is only in `Node`-derived objects that are created but never added to the tree. None were found.

## Findings

Severity: **H** worth fixing, **M** worth fixing when nearby, **L** note only.

| ID | Sev | Where | What | Why it matters |
|----|-----|-------|------|----------------|
| M1 | H | `OverlayWidget.Visibility.cs`, `EditHistory.Delete/Show`, `LayoutCleanup` | Delete is a soft delete. The node, its textures and (for GIFs) every frame stay until the next start. Undone duplicates and undone drops also stay | Delete 20 big GIFs in a session and all 20 stay in RAM and VRAM. "Deleted" `ChatWidget`s keep creating cards and running `_Process` (`AddMessage` ignores `Deleted`) |
| M2 | H | `ImageContent`, `ImageWidget._Ready`, `GifSprite`, `ImageBlur.CreateTexture` | Each image widget decodes its own file. A GIF is decoded to `byte[]`, copied to `Image`, mipmapped, copied again and uploaded. Duplicating a widget decodes again. A drop decodes the file twice (probe, then widget) | N copies of one GIF cost N times the memory. Source is capped at 200 MB per file, but mipmaps add a third and the managed arrays linger until a gen 2 GC |
| M3 | M | `FloatingPanel`, `ConfigMenu` | Closed panels are freed. A `WidgetMenu` list that was closed (not reopened) stays hidden in the tree until the next open | One hidden list. Bounded. Note only |
| M4 | M | `Main.cs` (`ChildEnteredTree` → `ChatWidget.Listen`), `ChatWidget.Listen` | Subscribes to `source.MessageReceived`, never unsubscribes. If a chat widget is ever freed, the source still calls its delegate on a disposed node. Re-entering the tree (reparent) subscribes twice | Latent crash and duplicate messages. Not hit today only because widgets are soft deleted |
| M5 | M | `EditHistory` | `UndoRedo` has no step limit. Each action keeps `Variant` values and holds the widget and settings objects alive | Small per step. Combined with M1 it means history pins deleted widgets |
| M6 | M | `SystemFontPicker.FontRow.Preview` | Hovering a row loads that whole font file (`Fonts.Load`, no cache). Rows keep it until the picker closes | Scrolling through hundreds of system fonts, some CJK fonts at 10 to 20 MB each, can reach hundreds of MB. Freed on close |
| M7 | L | `Fonts.Cache`, `SmoothFont.Copies` | Never trimmed, and not cleared when `LayoutCleanup` removes the font file. `SmoothFont` keeps one MSDF copy per base font | One entry per font file. Bounded |
| M8 | L | `Sounds._streams`, `Sounds._voices` | Streams stay cached after the file is removed. `_voices` is keyed by `SoundSettings` and never pruned, so settings of widgets that are gone stay pinned | A few KB to MB. Bounded by files and widgets |
| M9 | L | `FileDrag` | COM drop target is re-registered on exit but the COM wrapper is not released | Process ends anyway. Note only |
| G1 | M | `ChatWidget._Process/MakeRoom/IsTooTall/FollowLayout`, `LayerList.FollowWidgets/FollowSelection`, `EditMode.Widgets` | LINQ (`Cast`, `Where`, `ToArray`, `Except`, `Reverse`, `OrderBy`) every frame, per widget | Steady garbage, so GC runs often. Visible as stutter, not growth |
| G2 | L | `ChatCard.ShowStyle`, `ChatFont.Create` | A new `FontVariation` per card and style change. Freed after, but they defeat font caching | Short lived. A shared cache by (bold, italic) would do |
| G3 | L | `Tooltip`, `PopupList` | A `CanvasLayer`, panel, label and `Transition` per tooltip, one per menu row | Many nodes per open menu, all freed with the menu |

## Checked and fine

| Area | Why it is fine |
|------|----------------|
| `Log` | Queue capped at 100. `LogWidget` unsubscribes and caps at 100 paragraphs |
| Chat cards | Leave via `MaxMessages`, height and time to live. `SmoothValue` snaps, so leave animations always finish and `QueueFree` runs |
| `Selection` | Boxes free themselves; `Clear` frees the rest |
| `LayerList` | Rows are removed and freed when a widget leaves `_widgets()` |
| `ConfigMenu.FitPages` | Checks `IsInstanceValid` after each `await` |
| `Modal`, `FloatingPanel` | Static `_current` is reset in `_ExitTree`. Close always ends in `QueueFree` |
| `AnonymousIrcChatSource` | One socket and one timer, reused on reconnect |
| `SpriteSheetFrames` | Keeps the last file only. Old `SpriteFrames` is freed with the old sprite |
| `GifDecoder` | `GCHandle` freed in `finally`; codec in `using` |

## Proposed changes

| ID | Change | Notes |
|----|--------|-------|
| M1 | A deleted widget goes idle: stop processing, ignore chat, drop heavy resources. Reload them on undo. Optionally free the node once it cannot be undone (history trimmed) | Smallest version: `ProcessMode = Disabled` for deleted widgets, and tell chat widgets to ignore messages. The existing comment says Disabled does not hide or silence, so it must be paired with the flags already used |
| M2 | An image cache keyed by file name, returning shared `ImageTexture` or `SpriteFrames`. Drop handler passes the already decoded content to the widget | New reusable class next to `ImageLoader`. Release when no widget uses it |
| M4 | Unsubscribe in `ChatWidget._ExitTree`. Subscribe once, guarded | Mirrors `LogWidget` |
| M5 | Set `UndoRedo.MaxSteps` (for example 200) | One line. Bounds what history pins |
| M6 | Share one preview font per path, drop the font when the mouse leaves | Or load only the first hovered row's font at a time |
| M7, M8 | Prune entries whose file no longer exists, on `LayoutCleanup.Run` | Small |
| G1 | Reuse buffers, avoid LINQ in per-frame code | Measure first. Likely only `ChatWidget` and `LayerList` matter |

## Maintainability and reusability

| Aspect | Plan |
|--------|------|
| Reuses | `LayoutCleanup` (already the place for removing stored files), `Transition` and `OverlayWidget.Deleted` hooks, the `LogWidget` unsubscribe pattern, `EditHistory` |
| New reusable parts | `ImageCache` (shared textures, ref counted); a debug memory readout in the Debug dropdown that any later work can use |
| Easy to change | One class per concern; no widget knows how images are cached |
| Documented | Add "Memory and lifetime" rules to `docs/code-style/`: who frees what, always unsubscribe from longer-lived objects, no LINQ in `_Process` |

## Not covered

- Native memory (GPU, audio, SkiaSharp) was not measured.
- The Windows-only parts (`FileDrag`, `Rebuild`, `WindowOrder`) were read, not run.
- No exported build was inspected.

</details>
