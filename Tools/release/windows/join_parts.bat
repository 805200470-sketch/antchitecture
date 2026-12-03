@echo off
rem Joins the downloaded parts back into AntGarden_Windows.zip (GitHub takes at most 2 GB a file).
rem Put this file in the same folder as AntGarden_Windows.zip.001, .002 ... and double-click it.
cd /d "%~dp0"
if not exist "AntGarden_Windows.zip.001" (echo AntGarden_Windows.zip.001 is not in this folder & pause & exit /b 1)
set "LIST=AntGarden_Windows.zip.001"
for %%i in (002 003 004) do if exist "AntGarden_Windows.zip.%%i" call set "LIST=%%LIST%%+AntGarden_Windows.zip.%%i"
echo joining %LIST%
copy /b %LIST% AntGarden_Windows.zip >nul || (echo joining failed & pause & exit /b 1)
for %%f in (AntGarden_Windows.zip) do echo done: AntGarden_Windows.zip, %%~zf bytes
echo Now right-click AntGarden_Windows.zip - Properties - tick "Unblock" - OK, then extract it.
pause
