---
status: resolved
trigger: "Exception has occurred: CLR/System.ExecutionEngineException; unhandled System.ExecutionEngineException in MonoGame.Framework.dll at line 9 of Client_Map.cs during runtime"
created: 2026-11-30
updated: 2026-11-30
---

## Symptoms

- expected: Application starts and displays background configured by Client_Settings.
- actual: Runtime stops on Client_Map.cs line 9 with System.ExecutionEngineException from MonoGame.Framework.dll.
- errors: System.ExecutionEngineException at GraphicsDevice.Clear(Client_Settings.Background_Color).
- timeline: Reported after fullscreen setting was connected to Windows_Handler.
- reproduction: Launch DesktopVK configuration with Client_Settings.fullscreen_Mode set true.

## Current Focus

- hypothesis: DesktopVK soft-fullscreen startup creates invalid native renderer/swapchain state, surfaced by first GraphicsDevice.Clear call.
- test: Compare soft fullscreen, windowed mode, and hardware fullscreen while leaving Color.Black clear unchanged.
- expecting: Crash follows soft-fullscreen mode rather than Color.Black value.
- next_action: None; verified resolved.

## Evidence

- timestamp: 2026-11-30
  observation: Client_Map.cs line 9 is first GraphicsDevice operation in Draw and reads Color.Black from Client_Settings.
- timestamp: 2026-11-30
  observation: Windows_Handler sets GraphicsDeviceManager.IsFullScreen from Client_Settings.fullscreen_Mode, currently true, before device initialization.
- timestamp: 2026-11-30
  observation: Visible DesktopVK with fullscreen true and HardwareModeSwitch false exits with Windows access violation 0xC0000005 (-1073741819).
- timestamp: 2026-11-30
  observation: Same DesktopVK code and Color.Black clear renders for 5 seconds when fullscreen is false.
- timestamp: 2026-11-30
  observation: Same fullscreen=true code renders for 5 seconds when HardwareModeSwitch is true.
- timestamp: 2026-11-30
  observation: WindowsDX12 also renders for 5 seconds with final fullscreen=true and HardwareModeSwitch=true configuration.
- timestamp: 2026-11-30
  observation: Final non-exclusive implementation keeps IsFullScreen false, uses a borderless screen-sized window, and renders on both DesktopVK and WindowsDX12.

## Eliminated

- hypothesis: Client_Settings.Background_Color or Color.Black causes GraphicsDevice.Clear failure.
  reason: Identical clear succeeds in windowed and hardware-fullscreen modes.
- hypothesis: Client_Map passes an invalid GraphicsDevice.
  reason: Identical instance renders successfully after changing only HardwareModeSwitch.

## Resolution

- root_cause: MonoGame DesktopVK soft-fullscreen path (IsFullScreen=true plus HardwareModeSwitch=false) crashes natively during first rendered frame; debugger surfaces access violation as ExecutionEngineException at GraphicsDevice.Clear.
- fix: Avoid both MonoGame fullscreen paths. Keep IsFullScreen and HardwareModeSwitch false; when fullscreen_Mode is enabled, use a borderless window sized to the current display.
- verification: DesktopVK and WindowsDX12 builds pass with zero warnings/errors; native window inspection shows no caption and exact 2560x1440 screen bounds on both backends; all test processes stopped.
- files_changed: Code/UI/Windows_Handler.cs
