# Spec: Front Window Test

Status: proposal, to be agreed.

A throwaway test: can a second, transparent Godot window show **above** the gameplay
in OBS? Follows part 2 of [Overlay.md](Overlay.md).

```
OBS sources, top to bottom
├── Front window    new: transparent, 1920x1080
├── Game capture
└── Main window     as now
```

## Test window

| Piece | Setting |
|-------|---------|
| Node | Built-in `Window`, added by `Main` |
| Title | `AchiOverlayOBS Front`, so OBS can tell the two apart |
| Window | `Borderless`, `Transparent`, `Unfocusable` |
| Background | `TransparentBg` on |
| Size | 1920x1080, content scaled as in the main window |
| Project: `display/window/per_pixel_transparency/allowed` | On |
| Project: `display/window/subwindows/embed_subwindows` | Off |

## Test content

Each item answers one question.

| Item | Question |
|------|----------|
| Solid square | Does it show over the game? |
| Half-transparent square | Is partial alpha kept? |
| Soft-edged gradient | Smooth, without dark or bright fringes? |
| Text with an outline | Are edges clean? |
| Something moving | Does the picture stay live? |

Use Godot's own nodes (`ColorRect`, `GradientTexture2D`, `Label`); no art.

## OBS capture methods

| Method | Setting |
|--------|---------|
| Game Capture | Specific window, "Allow Transparency" on |
| Window Capture | Capture Method `Windows 10 (1903 and up)` |

## Checks

Run for both methods.

| Check | Pass |
|-------|------|
| Transparency | The game shows through; partial alpha looks right |
| Right window | OBS picks the front window, and the main source still picks the main one |
| Behind other windows | Stays live |
| Fullscreen game running | Stays live and transparent |
| After rebuild and restart | OBS picks both up again by itself |
| Main window | Popups (dropdowns, colour picker), tooltips and modals still show in its capture |
| Desktop use | The front window does not get in the way of clicks or the taskbar |
| Performance | No noticeable drop in game or stream frame rate |

## If it fails

Change one thing at a time.

| Problem | Try |
|---------|-----|
| Black or glitching background | Vulkan instead of D3D12 ([Godot issue](https://github.com/godotengine/godot/issues/115878)) |
| Opaque only at full screen size | A window one pixel larger or smaller |
| Window blocks desktop clicks | `MousePassthrough`, or send it to the back as `WindowOrder` does |
| Popups missing from the main capture | Keep them embedded per viewport (`GuiEmbedSubwindows`) |
| No method keeps alpha | Compare a green window with Chroma Key, and Spout2 |

## Iterations

The test code is not merged. Only the results are kept, in this spec.

| #    | Build | Check |
|------|-------|-------|
| 1    | Project settings and the test window with its content | Both windows open; the main one works as before |
| 2    | Nothing: set up OBS and run the checks | Results filled in below |
| 3    | Only if needed: fixes from "If it fails" | Failed checks run again |
| ➡️ 4 | Remove the test code; decide the next step | Game as before |

## Results

On the desktop, before OBS:

| Finding | Detail |
|---------|--------|
| Transparency works | With D3D12, at full screen size |
| Clicks were blocked | Fixed with `MousePassthrough` |
| Not in the taskbar | Now a normal half-size window, without `Borderless`, `Unfocusable` or `MousePassthrough` |

In OBS:

| Check | Game Capture | Window Capture |
|-------|--------------|----------------|
| Transparency | | Pass: also borderless, full size, over gameplay |
| Right window | | Picks the front window |
| Behind other windows | | Pass |
| Fullscreen game running | | |
| After rebuild and restart | | Usually works by itself; once needed the front window source disabled and reselected |
| Main window | | |
| Desktop use | | Clicks pass through with `MousePassthrough`; OBS still captures |
| Performance | | OBS fine: 59.94 FPS, 1.4 ms per frame, 0.1% rendering lag, no encoding lag |

## Not included

| What | Note |
|------|------|
| Choosing widgets for the front window | Its own spec if the test passes. Idea: share the main window's `World2D` and filter by visibility layer |
| Effects on the gameplay, such as frosted blur | Godot can't see the game capture |
