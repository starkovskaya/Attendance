namespace Attendance.Domain;

public class Discipline : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public List<CourseGroupAssignment> CourseAssignments { get; set; } = new();
}
