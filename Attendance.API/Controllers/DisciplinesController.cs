using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/disciplines")]
public class DisciplinesController(IRepository<Discipline> repository, EntityValidator validator)
    : CrudController<Discipline, DisciplineRequest>(repository, validator)
{
    protected override void Apply(Discipline entity, DisciplineRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.Code = request.Code.Trim();
    }
}
