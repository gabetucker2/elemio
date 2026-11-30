---
status: resolved
trigger: "project isn't building and is getting 10 warnings/2 errors when I hit F5 in VS Code"
created: 2026-11-30
updated: 2026-11-30
---

## Symptoms

- expected: F5 builds and launches selected elemio project.
- actual: Build fails after copy retries.
- errors: MSB3027 and MSB3021 copying apphost.exe to elemio.exe.
- timeline: Not supplied.
- reproduction: Run VS Code F5 build while prior DesktopVK game process remains active.

## Current Focus

- hypothesis: Existing DesktopVK process locks bin/Debug/net10.0/elemio.exe.
- test: Inspect process named by MSBuild, stop exact process, rebuild same project.
- expecting: Build succeeds with zero warnings and zero errors after lock release.
- next_action: None; verified resolved.

## Evidence

- timestamp: 2026-11-30T15:38:50-05:00
  observation: PID 12344 runs DesktopVK bin/Debug/net10.0/elemio.exe; parent PID 38968 is dotnet run for DesktopVK.
- timestamp: 2026-11-30
  observation: MSBuild reports 10 MSB3026 retry warnings, then MSB3027 and MSB3021 because PID 12344 locks elemio.exe.

## Eliminated

- hypothesis: User source contains compiler errors.
  reason: Content project builds; failure occurs only during apphost copy after compilation.

## Resolution

- root_cause: Existing DesktopVK game process PID 12344 held elemio.exe open, preventing MSBuild from replacing apphost output.
- fix: Stopped exact stale game process after verifying its executable path matched project output.
- verification: Repeated same DesktopVK dotnet build; succeeded with 0 warnings and 0 errors in 1.30 seconds.
- files_changed: None in application source or VS Code configuration.
