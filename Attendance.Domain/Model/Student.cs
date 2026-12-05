namespace Attendance.Domain;

public class Student : Entity
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string RecordBookNumber { get; set; } = string.Empty;
    public StudentStatus Status { get; set; }
    public DateTime DateOfEnrollment { get; set; }
    public DateTime? DateOfExpulsion { get; set; }

    // Внешний ключ
    public int GroupId { get; set; }

    // Навигационные свойства
    public Group? Group { get; set; }
    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
}
