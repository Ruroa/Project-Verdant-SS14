@echo off
dotnet build Content.Client --configuration Release
if errorlevel 1 exit /b 1
dotnet run --project Content.Server --configuration Release
pause
