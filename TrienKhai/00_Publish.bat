@echo off
setlocal
pushd "%~dp0"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -ExecutionPolicy RemoteSigned -File "%~dp0N6.ps1" Publish
set "rc=%errorlevel%"
popd
if not "%N6_NONINTERACTIVE%"=="1" pause
exit /b %rc%
