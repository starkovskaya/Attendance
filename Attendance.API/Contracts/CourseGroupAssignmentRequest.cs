using Attendance.Domain;

namespace Attendance.API.Contracts;

public record CourseGroupAssignmentRequest(int GroupId, int DisciplineId, int MainTeacherId, int Semester);
