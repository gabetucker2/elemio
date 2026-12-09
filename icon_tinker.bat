@echo off
setlocal

set "ICON_TINKER_SCRIPT=%~dp0Scripts\Miscellaneous\icon_tinker.py"

if not exist "%ICON_TINKER_SCRIPT%" (
    echo Icon Tinker script not found:
    echo %ICON_TINKER_SCRIPT%
    pause
    exit /b 1
)

where pyw.exe >nul 2>&1
if not errorlevel 1 (
    start "" pyw.exe -3 "%ICON_TINKER_SCRIPT%"
    exit /b 0
)

where pythonw.exe >nul 2>&1
if not errorlevel 1 (
    start "" pythonw.exe "%ICON_TINKER_SCRIPT%"
    exit /b 0
)

echo Python 3 with Tkinter is required to run Icon Tinker.
pause
exit /b 1
