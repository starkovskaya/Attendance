@echo off
cd /d "%~dp0"
dotnet build Attendance.sln
if errorlevel 1 (pause & exit /b 1)
start "Attendance API" cmd /k dotnet run --project Attendance.API --no-build --no-launch-profile --urls http://127.0.0.1:5187
start "Attendance Front" cmd /k dotnet run --project Attendance.Front --no-build --no-launch-profile --urls http://127.0.0.1:5186
echo Откройте http://localhost:5186 после запуска обоих проектов.
pause
