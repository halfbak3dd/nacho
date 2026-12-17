@echo off
setlocal
cd /d "%~dp0"
if not exist "bin\larp-official-fallback.exe" (
  echo The official fallback executable is missing from bin\.
  echo Extract the optional package again and copy the files back.
  pause
  exit /b 1
)
copy /y "bin\larp-official-fallback.exe" "bin\larp.exe" >nul
if errorlevel 1 (
  echo Could not restore the official engine executable. Close the game and try again.
  pause
  exit /b 1
)
echo Official LumeGX 1.0.8 engine executable restored.
echo Start the game again with "Play Nacho Launcher.exe".
pause
