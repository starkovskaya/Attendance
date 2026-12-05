using Attendance.Domain;

namespace Attendance.API.Contracts;

public record TeacherRequest(string LastName, string FirstName, string? MiddleName, string Position);
