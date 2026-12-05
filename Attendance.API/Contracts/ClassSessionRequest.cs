using Attendance.Domain;

namespace Attendance.API.Contracts;

public record ClassSessionRequest(int CourseGroupAssignmentId, DateTime PlannedDateTime, int DurationMinutes, string Room, SessionType SessionType, bool IsHeld, DateTime? ActualDateTime);
