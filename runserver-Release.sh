#!/bin/sh
dotnet build Content.Client --configuration Release || exit $?
dotnet run --project Content.Server --configuration Release
printf 'Press Enter to continue...'
read -r _
