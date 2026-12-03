@echo off
dotnet restore SpaceStation14.slnx
if errorlevel 1 exit /b %errorlevel%

dotnet clean SpaceStation14.slnx --configuration Release
if errorlevel 1 exit /b %errorlevel%

dotnet build Content.Client --configuration Release --no-restore
if errorlevel 1 exit /b %errorlevel%

dotnet build Content.Server --configuration Release --no-restore
if errorlevel 1 exit /b %errorlevel%

Start "Client" "runclient-Release.bat"
Start "Server" "runserver-Release.bat"
