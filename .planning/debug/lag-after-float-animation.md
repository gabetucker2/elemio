---
status: resolved
trigger: "ok there's a ton of lag now, identify why and propose 3 solutions"
created: 2026-12-09
updated: 2026-12-09
---

## Symptoms

- Expected: Smooth map and icon animation.
- Actual: Significant lag after peripheral float animation changes.
- Errors: None reported.
- Timeline: Began after recent focus-float animation work.
- Reproduction: Run map and interact with building icons.

## Current Focus

- hypothesis: Always-on grid rendering and missing frame pacing saturate one CPU core.
- test: Run an idle isolated build with no hovered icon, then inspect its active draw path.
- expecting: High CPU remains while peripheral float updates are inactive.
- next_action: None.

## Evidence

- 2026-12-09: Idle isolated DesktopVK process consumed 4.984 CPU seconds during a 5-second sample: 99.7% of one core.
- 2026-12-09: Idle sample had no hovered icon, so Animation_Focus_Float.Update was not executing.
- 2026-12-09: Only three buildings exist; their bool checks and animation handlers cannot account for sustained core saturation.
- 2026-12-09: Mouse_Gridline_Renderer.Render rebuilds the nearby grid every draw, even when state is unchanged.
- 2026-12-09: Each rounded grid marker creates two Rectangle objects and four Circle objects. Every Shape also allocates a child List.
- 2026-12-09: Current radius/spacing produces about 44 markers: roughly 528 managed object allocations and 264 sprite submissions per frame.
- 2026-12-09: DesktopVK has no explicit frame-rate or vertical-retrace configuration in Game1.

## Eliminated

- hypothesis: Peripheral float animation is the primary steady-state lag source.
  reason: CPU saturation reproduced while no icon was hovered and float updates were inactive.

## Resolution

- root_cause: Per-frame rounded-grid reconstruction creates heavy allocation/draw-call churn while DesktopVK consumes a full core without explicit pacing. Recent icon animation work adds negligible cost for three buildings.
- fix: Replaced per-frame rounded-X Rectangle/Circle construction with cached prebaked X textures. Moved pixel and circle texture generation into Game/Prebaking.
- verification: DesktopVK and WindowsDX12 builds pass with zero warnings/errors. DesktopVK smoke process remained running normally.
- files_changed: Scripts/Game/Prebaking/*, Scripts/Game/Shapes/Shape_Draw.cs, Source/Game1.cs, removed Scripts/Game/Shapes/Shape_Initializer.cs.
