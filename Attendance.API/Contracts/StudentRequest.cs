using Attendance.Domain;

namespace Attendance.API.Contracts;

public record StudentRequest(string LastName, string FirstName, string? MiddleName, string RecordBookNumber, StudentStatus Status, DateTime DateOfEnrollment, DateTime? DateOfExpulsion, int GroupId);
