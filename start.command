#!/bin/zsh
cd "${0:A:h}"
if command -v dotnet >/dev/null 2>&1; then
    attendance_dotnet=dotnet
else
    attendance_dotnet=/usr/local/share/dotnet/dotnet
fi
"$attendance_dotnet" build Attendance.sln || exit 1
"$attendance_dotnet" run --project Attendance.API --no-build --no-launch-profile --urls http://127.0.0.1:5187 &
api_pid=$!
trap 'kill "$api_pid" 2>/dev/null' EXIT INT TERM
"$attendance_dotnet" run --project Attendance.Front --no-build --no-launch-profile --urls http://127.0.0.1:5186
