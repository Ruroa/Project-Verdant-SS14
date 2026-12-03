@echo off
dotnet clean SpaceStation14.slnx --configuration Release
if errorlevel 1 exit /b %errorlevel%

dotnet build Content.Client --configuration Release
if errorlevel 1 exit /b %errorlevel%

dotnet build Content.Server --configuration Release
if errorlevel 1 exit /b %errorlevel%

Start "Client" "runclient-Release.bat"
Start "Server" "runserver-Release.bat"
