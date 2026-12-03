@echo off
setlocal
pushd "%~dp0"
if errorlevel 1 goto failed

echo Restoring NuGet packages...
dotnet restore SpaceStation14.slnx
if errorlevel 1 goto failed

echo Building Release client...
dotnet build Content.Client --configuration Release --no-restore
if errorlevel 1 goto failed

echo Building Release server...
dotnet build Content.Server --configuration Release --no-restore
if errorlevel 1 goto failed

echo Starting server...
start "PV Server" cmd /k "dotnet run --project Content.Server --configuration Release --no-build"
if errorlevel 1 goto failed
timeout /t 3 /nobreak >nul

echo Starting client...
start "PV Client" cmd /k "dotnet run --project Content.Client --configuration Release --no-build"
if errorlevel 1 goto failed

popd
exit /b 0

:failed
echo.
echo Build or startup preparation failed. Check the error above.
pause
popd
exit /b 1
