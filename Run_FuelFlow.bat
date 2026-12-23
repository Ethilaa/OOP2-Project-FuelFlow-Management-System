@echo off
title FuelFlow - Fuel Management System
cd /d "%~dp0"
echo Starting FuelFlow Fuel Management System...
dotnet run --project FuelManagementSystem.csproj --configuration Release
pause
