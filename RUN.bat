@echo off
setlocal
start "" /wait "%~dp0Assassins-Creed-VR-Port-Hub.exe"
set "hub_exit=%errorlevel%"
if not "%hub_exit%"=="0" pause
exit /b %hub_exit%
