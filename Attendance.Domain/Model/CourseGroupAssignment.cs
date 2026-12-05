namespace Attendance.Domain;

public class CourseGroupAssignment : Entity
{
    public int Semester { get; set; }

    // Внешние ключи
    public int GroupId { get; set; }
    public int DisciplineId { get; set; }
    public int MainTeacherId { get; set; }

    // Навигационные свойства
    public Group? Group { get; set; }
    public Discipline? Discipline { get; set; }
    public Teacher? MainTeacher { get; set; }

    public List<ClassSession> ClassSessions { get; set; } = new();
}
