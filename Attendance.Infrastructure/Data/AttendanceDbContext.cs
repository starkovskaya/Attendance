using Attendance.Domain;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Data;

public class AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<CourseGroupAssignment> CourseGroupAssignments => Set<CourseGroupAssignment>();
    public DbSet<ClassSession> ClassSessions => Set<ClassSession>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<TeacherReplacement> TeacherReplacements => Set<TeacherReplacement>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Student>().HasOne(x => x.Group).WithMany(x => x.Students).HasForeignKey(x => x.GroupId);
        model.Entity<CourseGroupAssignment>().HasOne(x => x.Group).WithMany(x => x.CourseAssignments).HasForeignKey(x => x.GroupId);
        model.Entity<CourseGroupAssignment>().HasOne(x => x.Discipline).WithMany(x => x.CourseAssignments).HasForeignKey(x => x.DisciplineId);
        model.Entity<CourseGroupAssignment>().HasOne(x => x.MainTeacher).WithMany(x => x.CourseAssignments).HasForeignKey(x => x.MainTeacherId);
        model.Entity<ClassSession>().HasOne(x => x.CourseGroupAssignment).WithMany(x => x.ClassSessions).HasForeignKey(x => x.CourseGroupAssignmentId);
        model.Entity<AttendanceRecord>().HasOne(x => x.Student).WithMany(x => x.AttendanceRecords).HasForeignKey(x => x.StudentId);
        model.Entity<AttendanceRecord>().HasOne(x => x.ClassSession).WithMany(x => x.AttendanceRecords).HasForeignKey(x => x.ClassSessionId);
        model.Entity<AttendanceRecord>().HasIndex(x => new { x.ClassSessionId, x.StudentId }).IsUnique();
        model.Entity<TeacherReplacement>().HasOne(x => x.ClassSession).WithOne(x => x.TeacherReplacement).HasForeignKey<TeacherReplacement>(x => x.ClassSessionId);
        model.Entity<TeacherReplacement>().HasOne(x => x.OriginalTeacher).WithMany(x => x.ReplacementsAsOriginal).HasForeignKey(x => x.OriginalTeacherId);
        model.Entity<TeacherReplacement>().HasOne(x => x.ReplacementTeacher).WithMany(x => x.ReplacementsAsSubstitute).HasForeignKey(x => x.ReplacementTeacherId);
        // Не позволяем удалять записи, на которые ссылается история занятий.
        foreach (var foreignKey in model.Model.GetEntityTypes().SelectMany(x => x.GetForeignKeys()))
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
