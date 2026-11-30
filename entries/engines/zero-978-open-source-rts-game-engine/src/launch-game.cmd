@echo off
title open-source-rts-game-engine
for /F "delims==\ " %%x in ("%*") do (
  if "%%~x" EQU "Game.Mod" (goto launch)
)

:choosemod
set /P mod="Select mod (ra, cnc, d2k, ts) or --exit: "
if /I "%mod%" EQU "--exit" (exit /b)
if "%mod%" EQU "ra" (goto launchmod)
if "%mod%" EQU "cnc" (goto launchmod)
if "%mod%" EQU "ts" (goto launchmod)
if "%mod%" EQU "d2k" (goto launchmod)
echo.
echo Unknown mod: %mod%
echo.
goto choosemod

:launchmod
cd %~dp0%
dotnet bin\open-source-rts-game-engine.dll -- Engine.EngineDir=".." Engine.LaunchPath="%~dpf0" Game.Mod=%mod% %*
goto end
:launch
cd %~dp0%
dotnet bin\open-source-rts-game-engine.dll -- Engine.EngineDir=".." Engine.LaunchPath="%~dpf0" %*

:end
if %errorlevel% neq 0 goto crashdialog
exit /b

:crashdialog
set logs=%AppData%\open-source-rts-game-engine\Logs
if exist %USERPROFILE%\Documents\open-source-rts-game-engine\Logs (set logs=%USERPROFILE%\Documents\open-source-rts-game-engine\Logs)
if exist Support\Logs (set logs=%cd%\Support\Logs)

echo ----------------------------------------
echo open-source-rts-game-engine has encountered a fatal error.
echo   * Log Files are available in %logs%
echo   * FAQ is available at https://github.com/open-source-rts-game-engine/open-source-rts-game-engine/wiki/FAQ
echo ----------------------------------------
pause
