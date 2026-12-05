using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/groups")]
public class GroupsController(IRepository<Group> repository, EntityValidator validator)
    : CrudController<Group, GroupRequest>(repository, validator)
{
    protected override void Apply(Group entity, GroupRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.StartYear = request.StartYear;
        entity.EducationLevel = request.EducationLevel.Trim();
    }
}
