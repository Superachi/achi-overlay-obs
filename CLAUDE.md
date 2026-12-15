# CLAUDE.md

## Working style

- Work in small iterations that a human can follow.
- Spec first: write a spec as a GitHub issue (see Specs) and get it agreed before implementing.
- Every spec has a "Maintainability and reusability" section: what existing code it reuses, what new parts others can reuse, how it stays easy to change, and how it gets documented.
- Every spec has a "Logging" part in its technical details: which events and failures it logs, in which category, at which level (see `docs/code-style/Logging.md`).
- Before specifying or building anything, check the spec issues and `docs/` for specs and notes on existing features, and reuse them (e.g. buttons are `ActionButton`).
- In a spec's iterations table, mark the current iteration with ➡️ in the `#` column: the one being built or checked, or else the next one. Move it when an iteration is done; remove it when all are.
- Keep files small, ideally under 200 lines.
- When splitting a long file, keep its parts together in a folder (see `docs/code-style/FolderStructure.md`).

## Specs

Specs are issues in `Superachi/achi-overlay-obs`, tracked on the [OBS overlay project board](https://github.com/users/Superachi/projects/9/views/1). Use the `gh` CLI.

- One issue per spec, with the spec as its body. Add every issue to the board.
- Always assign labels to a new issue. Pick from the repo's existing labels (`gh label list`), as many as fit: what the user sees (`visible to end-user` or `invisible to end-user`), what it is (`widget`, `app ui`, `reusable component`), and the kind of work (`refactor`, `docs`, `bug`). Don't invent new labels without asking.
- Title: a short description of the feature, without a "Spec:" prefix.
- Keep the body up to date as the spec changes, including the iterations table.
- Keep wording concise in the issue and in review comments: short sentences, tables and bullets, so it scans easily.
- Only the technical details may be verbose. Put them in a collapsible `<details><summary>Technical details</summary>` block, and keep the whole body under GitHub's 65,536 character limit.
- `docs/ai-specs/` holds older specs: read them, but don't add new ones. A change to one gets a new issue that links to it.

Order the body like this:

| # | Part              | Holds                                                           |
|---|-------------------|-----------------------------------------------------------------|
| 0 | Branch (first line) | ``**Branch:** `<branch-name>` ``, so it can be checked out by hand. The planned name until built; then the branch actually used |
| 1 | Summary           | What and why, briefly, easy for humans to understand            |
| 2 | Open questions    | What still needs deciding                                       |
| 3 | Iterations        | The proposed iterations, with the current one marked            |
| 4 | Testing           | The feature's behaviour, written as what the user should test   |
| 5 | Technical details | Everything else, including "Maintainability and reusability"    |

When an open question is answered, remove it and work the answer into the rest of the spec. Drop the section once it is empty.

Open questions are a table `Question | Impact | Proposal`, ordered by impact, so the user can answer in a short time. Write the impact with its coloured emoji (🔴 High, 🟡 Mid, 🟢 Low), as in the review table:

| Impact | Meaning | What to do |
|--------|---------|------------|
| 🔴 High | Changes what the user sees or does, the scope, data on disk, or is costly to reverse later | Ask; the user decides |
| 🟡 Mid  | Changes behaviour in a noticeable but contained way, or a setting's default | Ask, with a recommended answer the user can accept in a word |
| 🟢 Low  | A detail the user would barely notice, or easy to change in the try-out | Don't ask: decide it, and list it as a bullet under *Decided* (not in the table) |

- Keep the table short: aim for at most 5 High/Mid questions. Merge related ones; if there are more, the spec is too big, so split it.
- Never ask what the code or docs can answer: look it up.

The Testing table replaces a separate behaviour section. Per case: the iteration it can be tested after, what to do (concrete steps in the game) and what the user should see.

Move the issue's Status as work goes:

| Status      | When                                  |
|-------------|---------------------------------------|
| Backlog     | Spec written, not yet agreed          |
| Ready       | Agreed, not started                   |
| In progress | Being built                           |
| In review   | All iterations built: pull request open, testing and code review |
| Done        | Tested by the user, review accepted and pull request merged, which closes the issue |

## Building a spec

When the user says `build <issue URL>`:

1. Read the issue.
2. If you have questions, ask them before building.
3. If not, create the feature branch (see Branches) and build the spec.

If questions come up while building, say so.

## Branches

Unless the user says otherwise, build each spec on its own branch, made from an up to date `origin/main`:

```
git fetch origin
git switch --no-track -c feature/<feature-name> origin/main
```

`<feature-name>` is short, lowercase and hyphenated.

While implementing a spec, commit and push the feature branch without asking. Don't end a turn with uncommitted changes.

## Pull requests

Every issue implementation reaches `main` through a pull request.

- Open it without asking once all iterations are built and pushed: `feature/<feature-name>` into `main`, before the code review.
- Keep the description short: `Closes #<issue>`, what changed (bullets) and what to watch when reviewing. Don't repeat the spec.
- Never merge without the user's approval.
- When approved, merge with a merge commit and this subject, because it becomes the release note. No squash or rebase:

```
gh pr merge <number> --merge --subject "Merge feature/<feature-name>: what it does (#<issue>)"
```

## Code review

The last step of every spec, once all iterations are built:

- An independent agent reviews the code: a new one, not a fork, so it doesn't share the builder's context or assumptions.
- It reviews everything the branch changes against `origin/main`, including uncommitted and new files.
- It reads the spec issue, this file and `docs/code-style/`, and changes nothing.
- Pass its findings on to the user in the format below. Fix only what the user chooses.
- Also post the findings as a comment on the spec's issue, in the same format. When findings are addressed, update that comment (edit it, don't add a new one) to show what was fixed.

Report a one-line verdict, then this table, ordered by severity, then what was checked and what was not:

| # | Severity | What you'd notice | Confidence | Suggested fix |
|---|----------|-------------------|------------|---------------|

## Code style

- When writing code, check `docs/code-style/` for a relevant doc and follow it.

## Logging

- Every feature logs through `Log.For("Category")`, never `GD.Print`. Read `docs/code-style/Logging.md` first.
- Log events and failures: what was loaded, saved, connected, skipped or failed, and every change to user data (`Data` category).
- Never log secrets, full chat text above Debug, or absolute paths.
- A new category goes in the list in `Log.cs`.

## Shell commands

- Edit files with the Edit and Write tools, not with scripts run in the shell.
- Never run a command that waits for input, such as a bare `cat`. Add `< /dev/null` when unsure.

## Running the game

When asked to start or stop the game, use these scripts, not Godot directly.

| Action | Script                              | Note                                        |
|--------|-------------------------------------|---------------------------------------------|
| Start  | `.\scripts\run-game\start-game.ps1` | Builds first; stays attached, so run it in the background |
| Stop   | `.\scripts\run-game\stop-game.ps1`  | Only closes a game started by the script    |

If the game is already running, don't ask to restart it after a change: the user does that with the in-game rebuild and restart button.

## Testing

- Never ask to take over the user's desktop (no computer use, no full-screen control).
- Run and test the game in a scratch copy of the project in `D:\ClaudeScratchpad\<task>\`, so the user's own layouts, config and Twitch login are never touched. Don't run the real project's game for tests.
- Drive it from inside the scratch copy: a test script (autoload) that posts events, sends input and saves viewport screenshots. Never commit that script to the real project.
- What can't be tested that way (real Twitch, OBS, the user's data) is listed as *not tested*.

## Releasing

Releases are made by the user, with `scripts/release/new-release.ps1`; see `docs/Releasing.md`. Don't push version tags unasked. Merge messages become the release notes: `Merge feature/<name>: what it does (#<issue>)`.

## Art

- No AI art: never draw or generate icons, images or other art.
- Icons come from Font Awesome Free, in `frontend/ui/theme/icons/`.

## Godot

- Refer to the official Godot docs: https://docs.godotengine.org/en/stable/
- Prefer what is built into Godot or recommended by its docs over third-party solutions.

## Documentation

- Keep it concise.
- Favour bullet points, diagrams and tables over paragraphs.
