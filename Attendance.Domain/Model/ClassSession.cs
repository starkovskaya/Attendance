namespace Attendance.Domain;

public class ClassSession : Entity
{
    public DateTime PlannedDateTime { get; set; }
    public int DurationMinutes { get; set; }
    public string Room { get; set; } = string.Empty;
    public SessionType SessionType { get; set; }
    public bool IsHeld { get; set; }
    public DateTime? ActualDateTime { get; set; }

    // Внешний ключ
    public int CourseGroupAssignmentId { get; set; }

    // Навигационные свойства
    public CourseGroupAssignment? CourseGroupAssignment { get; set; }
    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
    public TeacherReplacement? TeacherReplacement { get; set; }
}
