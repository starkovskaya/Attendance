using Attendance.Domain;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Attendance.API.Controllers;

public class EntityValidator(AttendanceDbContext db)
{
    public async Task<string?> ValidateAsync(Entity entity)
    {
        switch (entity)
        {
            case Group x:
                if (string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.EducationLevel) || x.StartYear < 1900 || x.StartYear > 2200)
                    return "Укажите название, уровень образования и корректный год набора.";
                break;
            case Student x:
                if (string.IsNullOrWhiteSpace(x.LastName) || string.IsNullOrWhiteSpace(x.FirstName))
                    return "Укажите имя и фамилию студента.";
                if (!Enum.IsDefined(x.Status) || x.DateOfEnrollment == default || x.DateOfExpulsion < x.DateOfEnrollment)
                    return "Проверьте статус студента и даты зачисления/выбытия.";
                if (!await db.Groups.AnyAsync(g => g.Id == x.GroupId)) return "Группа не найдена.";
                if (!string.IsNullOrWhiteSpace(x.RecordBookNumber) && await db.Students.AnyAsync(s => s.Id != x.Id && s.RecordBookNumber == x.RecordBookNumber))
                    return "Номер зачётной книжки уже используется.";
                break;
            case Teacher x:
                if (string.IsNullOrWhiteSpace(x.LastName) || string.IsNullOrWhiteSpace(x.FirstName)) return "Укажите имя и фамилию преподавателя.";
                break;
            case Discipline x:
                if (string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Code)) return "Укажите название и код дисциплины.";
                break;
            case CourseGroupAssignment x:
                if (x.Semester < 1 || x.Semester > 20) return "Семестр должен быть от 1 до 20.";
                if (!await db.Groups.AnyAsync(g => g.Id == x.GroupId) || !await db.Disciplines.AnyAsync(d => d.Id == x.DisciplineId)
                    || !await db.Teachers.AnyAsync(t => t.Id == x.MainTeacherId)) return "Группа, дисциплина или преподаватель не найдены.";
                break;
            case ClassSession x:
                if (x.PlannedDateTime == default || x.DurationMinutes <= 0 || !Enum.IsDefined(x.SessionType)) return "Проверьте дату, длительность и тип занятия.";
                if (x.IsHeld && x.ActualDateTime == null) return "Укажите фактическую дату проведённого занятия.";
                if (!await db.CourseGroupAssignments.AnyAsync(a => a.Id == x.CourseGroupAssignmentId)) return "Назначение дисциплины группе не найдено.";
                if (x.Id != 0 && await db.AttendanceRecords.AnyAsync(a => a.ClassSessionId == x.Id))
                {
                    var original = await db.ClassSessions.AsNoTracking().FirstAsync(s => s.Id == x.Id);
                    if (original.CourseGroupAssignmentId != x.CourseGroupAssignmentId) return "Нельзя менять назначение занятия с сохранённой посещаемостью.";
                }
                break;
            case AttendanceRecord x:
                if (!Enum.IsDefined(x.Status)) return "Неизвестный статус посещения.";
                var student = await db.Students.FindAsync(x.StudentId);
                var session = await db.ClassSessions.AsNoTracking().Include(s => s.CourseGroupAssignment).FirstOrDefaultAsync(s => s.Id == x.ClassSessionId);
                if (student == null || session == null) return "Студент или занятие не найдены.";
                if (student.GroupId != session.CourseGroupAssignment!.GroupId) return "Студент не входит в группу занятия.";
                if (await db.AttendanceRecords.AnyAsync(a => a.Id != x.Id && a.ClassSessionId == x.ClassSessionId && a.StudentId == x.StudentId))
                    return "Посещение этого студента уже отмечено. Измените существующую отметку.";
                break;
            case TeacherReplacement x:
                var lesson = await db.ClassSessions.AsNoTracking().Include(s => s.CourseGroupAssignment).FirstOrDefaultAsync(s => s.Id == x.ClassSessionId);
                if (lesson == null) return "Занятие не найдено.";
                if (x.OriginalTeacherId != lesson.CourseGroupAssignment!.MainTeacherId) return "Исходный преподаватель должен совпадать с преподавателем дисциплины.";
                if (x.OriginalTeacherId == x.ReplacementTeacherId) return "Выберите другого преподавателя для замены.";
                if (!await db.Teachers.AnyAsync(t => t.Id == x.ReplacementTeacherId)) return "Заменяющий преподаватель не найден.";
                if (string.IsNullOrWhiteSpace(x.Reason)) return "Укажите причину замены.";
                if (await db.TeacherReplacements.AnyAsync(t => t.Id != x.Id && t.ClassSessionId == x.ClassSessionId)) return "Для занятия уже указана замена.";
                break;
        }
        return null;
    }
}
