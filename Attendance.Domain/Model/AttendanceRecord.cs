namespace Attendance.Domain;

public class AttendanceRecord : Entity
{
    public AttendanceStatus Status { get; set; }
    public string? Comment { get; set; }

    // Внешние ключи
    public int ClassSessionId { get; set; }
    public int StudentId { get; set; }

    // Навигационные свойства
    public ClassSession? ClassSession { get; set; }
    public Student? Student { get; set; }
}
