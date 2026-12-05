using Attendance.Domain;

namespace Attendance.API.Contracts;

public record TeacherReplacementRequest(int ClassSessionId, int OriginalTeacherId, int ReplacementTeacherId, string Reason);
