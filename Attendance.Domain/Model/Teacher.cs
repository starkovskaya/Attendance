namespace Attendance.Domain;

public class Teacher : Entity
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Position { get; set; } = string.Empty;

    public List<CourseGroupAssignment> CourseAssignments { get; set; } = new();
    public List<TeacherReplacement> ReplacementsAsOriginal { get; set; } = new();
    public List<TeacherReplacement> ReplacementsAsSubstitute { get; set; } = new();

}
