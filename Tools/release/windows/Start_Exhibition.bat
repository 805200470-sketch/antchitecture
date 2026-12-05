@echo off
rem antchitecture - exhibition launcher (12-03).
rem Full screen at the display's own resolution, the pad's controls shown top left, the visitors' things from the
rem Uploads folder next to this file (if it is there), and the game reopened by itself if it ever closes or crashes.
rem To stop for good: close this black window first, then quit the game (Alt+F4).
title antchitecture - exhibition (close this window first to stop)
cd /d "%~dp0"
set "UP="
if exist "%~dp0Uploads\" set UP=-uploads "%~dp0Uploads"
:loop
echo [%date% %time%] starting antchitecture
start "" /wait "%~dp0antchitecture.exe" -controls -screen-fullscreen 1 -lang en -idlelang en %UP%
echo [%date% %time%] the game closed - reopening in 5 seconds (close this window to stop)
timeout /t 5 /nobreak >nul
goto loop
