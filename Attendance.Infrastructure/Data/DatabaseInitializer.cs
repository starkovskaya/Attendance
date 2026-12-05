using Attendance.Domain;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(AttendanceDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Groups.AnyAsync()) return;
        var group = new Group { Name = "ИСТ-332", StartYear = 2023, EducationLevel = "Бакалавриат" };
        db.Groups.Add(group);
        var teachers = new Teacher[]
        {
            new() { LastName = "Давыдова", FirstName = "Екатерина", MiddleName = "Викторовна" },
            new() { LastName = "Мальцева", FirstName = "Ольга", MiddleName = "Львовна" },
            new() { LastName = "Гунина", FirstName = "Елена", MiddleName = "Викторовна" },
            new() { LastName = "Волошинов", FirstName = "Денис", MiddleName = "Вячеславович" },
            new() { LastName = "Бояшова", FirstName = "Елена", MiddleName = "Петровна" },
            new() { LastName = "Долгая", FirstName = "Нина", MiddleName = "Александровна" },
            new() { LastName = "Акимов", FirstName = "Сергей", MiddleName = "Викторович" },
            new() { LastName = "Шабанов", FirstName = "Александр", MiddleName = "Павлович" },
            new() { LastName = "Шиян", FirstName = "Павел", MiddleName = "Анатольевич" },
            new() { LastName = "Климов", FirstName = "Алексей", MiddleName = null },
            new() { LastName = "Панихидников", FirstName = "Сергей", MiddleName = "Александрович" },
            new() { LastName = "Халепа", FirstName = "Сергей", MiddleName = "Леонидович" },
        };
        db.Teachers.AddRange(teachers);
        var subjects = new Discipline[]
        {
            new() { Name = "Инструментальные средства информационных систем", Code = "D01" },
            new() { Name = "Безопасность жизнедеятельности", Code = "D02" },
            new() { Name = "Компьютерные технологии в рекламе и дизайне", Code = "D03" },
            new() { Name = "Мультимедиа-технологии в проектировании и дизайне", Code = "D04" },
            new() { Name = "Промышленный дизайн", Code = "D05" },
            new() { Name = "Проектирование интерфейсов информационных систем", Code = "D06" },
            new() { Name = "Предметно-ориентированное проектирование автоматизированных систем управления", Code = "D07" },
            new() { Name = "Проектирование средств визуальной коммуникации", Code = "D08" },
        };
        db.Disciplines.AddRange(subjects);
        db.Students.Add(new Student { LastName = "Гайворонский", FirstName = "Дмитрий", MiddleName = "Евгеньевич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Иванова", FirstName = "Анастасия", MiddleName = "Алексеевна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Камалова", FirstName = "Фатима", MiddleName = "Джафаровна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Кириллов", FirstName = "Артем", MiddleName = "Викторович", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Кирсанов", FirstName = "Владислав", MiddleName = "Игоревич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Коваленко", FirstName = "Никита", MiddleName = "Евгеньевич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Коваль", FirstName = "Милана", MiddleName = "Юрьевна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Комиссарова", FirstName = "Маргарита", MiddleName = "Викторовна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Ландин", FirstName = "Дмитрий", MiddleName = "Сергеевич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Латышев", FirstName = "Никита", MiddleName = "Вячеславович", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Литвиненко", FirstName = "Кирилл", MiddleName = "Денисович", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Лычагина", FirstName = "Евлалия", MiddleName = "Романовна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Масликова", FirstName = "Елизавета", MiddleName = "Павловна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Паничева", FirstName = "Анастасия", MiddleName = "Валерьевна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Сивцева", FirstName = "Анна", MiddleName = "Борисовна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Старковская", FirstName = "Елизавета", MiddleName = "Олеговна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Феденко", FirstName = "Андрей", MiddleName = "Алексеевич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Фролова", FirstName = "Екатерина", MiddleName = "Сергеевна", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        db.Students.Add(new Student { LastName = "Хоробрых", FirstName = "Ярослав", MiddleName = "Дмитриевич", Group = group, Status = StudentStatus.Active, DateOfEnrollment = new DateTime(2023, 9, 1) });
        var assignments = new CourseGroupAssignment[]
        {
            new() { Group = group, Discipline = subjects[0], MainTeacher = teachers[0], Semester = 7 },
            new() { Group = group, Discipline = subjects[1], MainTeacher = teachers[1], Semester = 7 },
            new() { Group = group, Discipline = subjects[2], MainTeacher = teachers[2], Semester = 7 },
            new() { Group = group, Discipline = subjects[3], MainTeacher = teachers[3], Semester = 7 },
            new() { Group = group, Discipline = subjects[4], MainTeacher = teachers[4], Semester = 7 },
            new() { Group = group, Discipline = subjects[5], MainTeacher = teachers[5], Semester = 7 },
            new() { Group = group, Discipline = subjects[5], MainTeacher = teachers[8], Semester = 7 },
            new() { Group = group, Discipline = subjects[6], MainTeacher = teachers[6], Semester = 7 },
            new() { Group = group, Discipline = subjects[6], MainTeacher = teachers[7], Semester = 7 },
            new() { Group = group, Discipline = subjects[7], MainTeacher = teachers[3], Semester = 7 },
            new() { Group = group, Discipline = subjects[7], MainTeacher = teachers[9], Semester = 7 },
        };
        db.CourseGroupAssignments.AddRange(assignments);
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 2, 13, 0, 0), DurationMinutes = 95, Room = "500/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 2, 14, 45, 0), DurationMinutes = 95, Room = "521/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[7], PlannedDateTime = new DateTime(2026, 11, 2, 16, 30, 0), DurationMinutes = 95, Room = "106/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 3, 9, 0, 0), DurationMinutes = 95, Room = "339/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[9], PlannedDateTime = new DateTime(2026, 11, 3, 10, 45, 0), DurationMinutes = 95, Room = "505/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 3, 13, 0, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[10], PlannedDateTime = new DateTime(2026, 11, 3, 14, 45, 0), DurationMinutes = 95, Room = "525/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 5, 9, 0, 0), DurationMinutes = 95, Room = "112/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 5, 10, 45, 0), DurationMinutes = 95, Room = "535/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 5, 13, 0, 0), DurationMinutes = 95, Room = "527/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 5, 14, 45, 0), DurationMinutes = 95, Room = "202/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[8], PlannedDateTime = new DateTime(2026, 11, 7, 10, 45, 0), DurationMinutes = 95, Room = "407/1", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[8], PlannedDateTime = new DateTime(2026, 11, 7, 13, 0, 0), DurationMinutes = 95, Room = "407/1", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[6], PlannedDateTime = new DateTime(2026, 11, 7, 14, 45, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[6], PlannedDateTime = new DateTime(2026, 11, 7, 16, 30, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 9, 9, 0, 0), DurationMinutes = 95, Room = "201/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 9, 10, 45, 0), DurationMinutes = 95, Room = "339/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 9, 13, 0, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 9, 14, 45, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 10, 9, 0, 0), DurationMinutes = 95, Room = "339/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 10, 10, 45, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 10, 13, 0, 0), DurationMinutes = 95, Room = "505/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 12, 9, 0, 0), DurationMinutes = 95, Room = "112/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 12, 10, 45, 0), DurationMinutes = 95, Room = "707/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 12, 13, 0, 0), DurationMinutes = 95, Room = "301/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 13, 9, 0, 0), DurationMinutes = 95, Room = "303/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 13, 10, 45, 0), DurationMinutes = 95, Room = "200/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 13, 13, 0, 0), DurationMinutes = 95, Room = "200/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 14, 10, 45, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 14, 13, 0, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 14, 14, 45, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 14, 16, 30, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 16, 10, 45, 0), DurationMinutes = 95, Room = "521/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 16, 13, 0, 0), DurationMinutes = 95, Room = "203/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[10], PlannedDateTime = new DateTime(2026, 11, 16, 14, 45, 0), DurationMinutes = 95, Room = "240/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[7], PlannedDateTime = new DateTime(2026, 11, 16, 16, 30, 0), DurationMinutes = 95, Room = "106/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 17, 9, 0, 0), DurationMinutes = 95, Room = "339/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[9], PlannedDateTime = new DateTime(2026, 11, 17, 10, 45, 0), DurationMinutes = 95, Room = "505/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 17, 13, 0, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[10], PlannedDateTime = new DateTime(2026, 11, 17, 14, 45, 0), DurationMinutes = 95, Room = "525/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 19, 9, 0, 0), DurationMinutes = 95, Room = "112/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 19, 10, 45, 0), DurationMinutes = 95, Room = "535/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 19, 13, 0, 0), DurationMinutes = 95, Room = "527/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 19, 14, 45, 0), DurationMinutes = 95, Room = "202/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 20, 13, 0, 0), DurationMinutes = 95, Room = "301/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 20, 14, 45, 0), DurationMinutes = 95, Room = "202/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[8], PlannedDateTime = new DateTime(2026, 11, 21, 10, 45, 0), DurationMinutes = 95, Room = "407/1", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[8], PlannedDateTime = new DateTime(2026, 11, 21, 13, 0, 0), DurationMinutes = 95, Room = "407/1", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[6], PlannedDateTime = new DateTime(2026, 11, 21, 14, 45, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 23, 9, 0, 0), DurationMinutes = 95, Room = "201/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 23, 10, 45, 0), DurationMinutes = 95, Room = "339/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 23, 13, 0, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 23, 14, 45, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 24, 10, 45, 0), DurationMinutes = 95, Room = "501/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[4], PlannedDateTime = new DateTime(2026, 11, 24, 13, 0, 0), DurationMinutes = 95, Room = "505/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[1], PlannedDateTime = new DateTime(2026, 11, 26, 9, 0, 0), DurationMinutes = 95, Room = "112/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[0], PlannedDateTime = new DateTime(2026, 11, 26, 10, 45, 0), DurationMinutes = 95, Room = "707/1", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 27, 9, 0, 0), DurationMinutes = 95, Room = "303/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 27, 10, 45, 0), DurationMinutes = 95, Room = "200/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 27, 13, 0, 0), DurationMinutes = 95, Room = "302/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 28, 10, 45, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 28, 13, 0, 0), DurationMinutes = 95, Room = "304/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[5], PlannedDateTime = new DateTime(2026, 11, 28, 14, 45, 0), DurationMinutes = 95, Room = "523/2", SessionType = (SessionType)0 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[3], PlannedDateTime = new DateTime(2026, 11, 30, 10, 45, 0), DurationMinutes = 95, Room = "521/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[2], PlannedDateTime = new DateTime(2026, 11, 30, 13, 0, 0), DurationMinutes = 95, Room = "302/2", SessionType = (SessionType)1 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[10], PlannedDateTime = new DateTime(2026, 11, 30, 14, 45, 0), DurationMinutes = 95, Room = "302/2", SessionType = (SessionType)2 });
        db.ClassSessions.Add(new ClassSession { CourseGroupAssignment = assignments[7], PlannedDateTime = new DateTime(2026, 11, 30, 16, 30, 0), DurationMinutes = 95, Room = "106/1", SessionType = (SessionType)0 });
        foreach (var (date, teacher) in new[] { (new DateTime(2026, 11, 23, 10, 45, 0), teachers[10]), (new DateTime(2026, 11, 26, 9, 0, 0), teachers[11]) })
        {
            var lesson = db.ClassSessions.Local.Single(x => x.PlannedDateTime == date);
            db.TeacherReplacements.Add(new TeacherReplacement { ClassSession = lesson, OriginalTeacher = teachers[1], ReplacementTeacher = teacher, Reason = "Замена по расписанию" });
        }
        await db.SaveChangesAsync();
    }
}
