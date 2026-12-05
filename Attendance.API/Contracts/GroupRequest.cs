using Attendance.Domain;

namespace Attendance.API.Contracts;

public record GroupRequest(string Name, int StartYear, string EducationLevel);
