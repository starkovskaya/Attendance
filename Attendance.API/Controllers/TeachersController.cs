using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/teachers")]
public class TeachersController(IRepository<Teacher> repository, EntityValidator validator)
    : CrudController<Teacher, TeacherRequest>(repository, validator)
{
    protected override void Apply(Teacher entity, TeacherRequest request)
    {
        entity.LastName = request.LastName.Trim();
        entity.FirstName = request.FirstName.Trim();
        entity.MiddleName = request.MiddleName;
        entity.Position = request.Position.Trim();
    }
}
