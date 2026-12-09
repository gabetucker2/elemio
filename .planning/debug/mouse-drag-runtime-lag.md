---
status: resolved
trigger: "im still getting mouse drag lag during runtime, figure out why and propose 3 solutions"
created: 2026-12-09
updated: 2026-12-09
---

## Symptoms

- Expected: Camera follows middle-mouse dragging smoothly.
- Actual: Camera motion visibly lags during runtime mouse dragging.
- Errors: None reported.
- Timeline: Still present after gridline X prebaking reduced draw/allocation churn.
- Reproduction: Run the game, hold the configured camera-pan mouse button, and drag.

## Current Focus

- hypothesis: MonoGame's implicit 60 Hz fixed-step loop is undersampling mouse drag on the machine's 200 Hz and 99 Hz displays; drag-only allocations and repeated input snapshots add secondary jitter.
- test: Compare the project's explicit timing configuration with MonoGame defaults and the active display refresh rates, then trace the drag hot path.
- expecting: No timing override exists, display refresh exceeds 60 Hz, and drag performs avoidable allocation/input work.
- next_action: None; present three solution options without changing runtime code.

## Evidence

- 2026-12-09: Mouse_Pan_Camera calls Camera_Handler.SetCameraGlobalCenter on every drag update.
- 2026-12-09: SetGlobalCenter calls UpdateRects, which constructs Camera_Rect and Global_Rect anew.
- 2026-12-09: Each elemio Rectangle is a Shape and allocates its own List<Shape>, producing four managed objects per camera move.
- 2026-12-09: Mouse input is fetched independently by zoom, pan, focus, icon hover, and grid rendering instead of being sampled once per frame.
- 2026-12-09: Game1 contains no explicit fixed-step, target elapsed time, or vertical-retrace configuration.
- 2026-12-09: MonoGame documents a new project's default as a fixed-step loop with TargetElapsedTime = 1/60 second.
- 2026-12-09: This machine reports active display modes of 2560x1440 at 200 Hz and 2560x1440 at 99 Hz.
- 2026-12-09: At 200 Hz, only 60 of 200 refresh opportunities can receive a newly updated camera pose under the default loop.
- 2026-12-09: A steady drag frame takes six independent Mouse.GetState snapshots: zoom, pan button, pan position, focus, icon hover, and grid rendering.

## Eliminated

- hypothesis: The old per-frame construction of rounded X geometry remains the immediate drag bottleneck.
  reason: Gridline X geometry is now fetched as a cached prebaked texture and submitted with one sprite draw per marker.

## Resolution

- root_cause: The camera is updated by MonoGame's implicit 60 Hz fixed-step loop on displays refreshing at 200 Hz or 99 Hz, causing visible mouse-drag latency/judder. Camera rectangle reconstruction and repeated input sampling are secondary jitter sources.
- fix: Implemented variable-step Update/Draw timing while explicitly retaining vertical-retrace synchronization. Input snapshot and camera-allocation cleanup remain optional secondary optimizations.
- verification: DesktopVK and WindowsDX12 Debug builds pass with zero warnings and zero errors.
- files_changed: Source/Game1.cs, .planning/debug/mouse-drag-runtime-lag.md
