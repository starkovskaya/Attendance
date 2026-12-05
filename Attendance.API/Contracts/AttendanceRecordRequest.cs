using Attendance.Domain;

namespace Attendance.API.Contracts;

public record AttendanceRecordRequest(int ClassSessionId, int StudentId, AttendanceStatus Status, string? Comment);
