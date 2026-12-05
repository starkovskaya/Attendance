using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/students")]
public class StudentsController(IRepository<Student> repository, EntityValidator validator)
    : CrudController<Student, StudentRequest>(repository, validator)
{
    protected override void Apply(Student entity, StudentRequest request)
    {
        entity.LastName = request.LastName.Trim();
        entity.FirstName = request.FirstName.Trim();
        entity.MiddleName = request.MiddleName;
        entity.RecordBookNumber = request.RecordBookNumber.Trim();
        entity.Status = request.Status;
        entity.DateOfEnrollment = request.DateOfEnrollment;
        entity.DateOfExpulsion = request.DateOfExpulsion;
        entity.GroupId = request.GroupId;
    }
}
