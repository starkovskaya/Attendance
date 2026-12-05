using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/coursegroupassignments")]
public class CourseGroupAssignmentsController(IRepository<CourseGroupAssignment> repository, EntityValidator validator)
    : CrudController<CourseGroupAssignment, CourseGroupAssignmentRequest>(repository, validator)
{
    protected override void Apply(CourseGroupAssignment entity, CourseGroupAssignmentRequest request)
    {
        entity.GroupId = request.GroupId;
        entity.DisciplineId = request.DisciplineId;
        entity.MainTeacherId = request.MainTeacherId;
        entity.Semester = request.Semester;
    }
}
