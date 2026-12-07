# Releasing

A version tag makes GitHub build the Windows app and put it on a **draft** release.
Spec: [#49](https://github.com/Superachi/achi-overlay-obs/issues/49).

## Make a release

1. On `main`, up to date and without changes:

   ```powershell
   .\scripts\release\new-release.ps1 0.2.0
   ```

2. Wait for the run under [Actions](https://github.com/Superachi/achi-overlay-obs/actions) (a few minutes).
3. Open [Releases](https://github.com/Superachi/achi-overlay-obs/releases), download the draft's zip and try it.
4. Edit the notes if needed and click `Publish release`.

## Test the pipeline

`-FromBranch` releases from any branch and leaves the branch as it was:

```powershell
.\scripts\release\new-release.ps1 0.0.1-test1 -FromBranch
```

Afterwards, delete the draft and its tag, here and on GitHub:

```powershell
gh release delete v0.0.1-test1 --cleanup-tag --yes
```

## Parts

| File | Does |
|------|------|
| `.github/workflows/release.yml` | Runs the scripts below on a `v*` tag |
| `scripts/release/new-release.ps1` | Sets the version, tags, pushes |
| `scripts/release/get-version.ps1` | Reads the version from `project.godot` |
| `scripts/release/install-godot.ps1` | Downloads Godot and its export templates |
| `scripts/export/export-game.ps1` | Exports the app (also for local use) |
| `scripts/release/pack-release.ps1` | Zips the export with the licence notices |
| `scripts/release/write-notes.ps1` | Writes the release page text |
| `scripts/release/new-draft.ps1` | Creates the draft release, replacing an earlier draft of the tag |
| `scripts/release/write-notices.ps1` | Rewrites `THIRD-PARTY-NOTICES.txt` |

## Good to know

| Topic | Detail |
|-------|--------|
| Version | `application/config/version` in `project.godot`; `About` shows it |
| What's new | One line per branch merged into `main` since the previous release, from the merge message: `Merge feature/name: what it does (#1)`. A fast-forward merge is not listed |
| Godot upgrade | The pipeline takes the version from the `.csproj` |
| Upgrading Godot, SkiaSharp or the icons | Export once, then run `write-notices.ps1` and commit the result |
| Suffixed versions | Godot warns that `0.1.0-beta1` is no valid file version; the exe's file properties lack it, the app is fine |
| Failed run | Re-run the job: it replaces a draft left behind. Or delete the tag and release again |
| Zip | Leaves out `libSkiaSharp.pdb`, 100 MB of debug symbols |
