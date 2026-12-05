namespace Attendance.Domain;

public class Group : Entity
{
    public string Name { get; set; } = string.Empty;
    public int StartYear { get; set; }
    public string EducationLevel { get; set; } = string.Empty;

    // Навигационные свойства
    public List<Student> Students { get; set; } = new();
    public List<CourseGroupAssignment> CourseAssignments { get; set; } = new();
}
