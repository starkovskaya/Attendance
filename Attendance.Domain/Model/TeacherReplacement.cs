namespace Attendance.Domain;

public class TeacherReplacement : Entity
{
    public string Reason { get; set; } = string.Empty;

    // Внешние ключи
    public int ClassSessionId { get; set; }
    public int OriginalTeacherId { get; set; }
    public int ReplacementTeacherId { get; set; }

    // Навигационные свойства
    public ClassSession? ClassSession { get; set; }
    public Teacher? OriginalTeacher { get; set; }
    public Teacher? ReplacementTeacher { get; set; }
}
