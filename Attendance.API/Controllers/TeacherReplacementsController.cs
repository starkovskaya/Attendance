using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/teacherreplacements")]
public class TeacherReplacementsController(IRepository<TeacherReplacement> repository, EntityValidator validator)
    : CrudController<TeacherReplacement, TeacherReplacementRequest>(repository, validator)
{
    protected override void Apply(TeacherReplacement entity, TeacherReplacementRequest request)
    {
        entity.ClassSessionId = request.ClassSessionId;
        entity.OriginalTeacherId = request.OriginalTeacherId;
        entity.ReplacementTeacherId = request.ReplacementTeacherId;
        entity.Reason = request.Reason.Trim();
    }
}
