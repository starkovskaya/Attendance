using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/classsessions")]
public class ClassSessionsController(IRepository<ClassSession> repository, EntityValidator validator)
    : CrudController<ClassSession, ClassSessionRequest>(repository, validator)
{
    protected override void Apply(ClassSession entity, ClassSessionRequest request)
    {
        entity.CourseGroupAssignmentId = request.CourseGroupAssignmentId;
        entity.PlannedDateTime = request.PlannedDateTime;
        entity.DurationMinutes = request.DurationMinutes;
        entity.Room = request.Room.Trim();
        entity.SessionType = request.SessionType;
        entity.IsHeld = request.IsHeld;
        entity.ActualDateTime = request.ActualDateTime;
    }
}
