using Attendance.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Attendance.API.Controllers;

[ApiController]
public abstract class CrudController<T, TRequest>(IRepository<T> repository, EntityValidator validator) : ControllerBase
    where T : Entity, new()
{
    protected abstract void Apply(T entity, TRequest request);

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await repository.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => await repository.GetByIdAsync(id) is { } entity ? Ok(entity) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(TRequest request)
    {
        var entity = new T();
        Apply(entity, request);
        var error = await validator.ValidateAsync(entity);
        if (error != null) return BadRequest(new { message = error });
        try { await repository.AddAsync(entity); }
        catch (DbUpdateException) { return Conflict(new { message = "Запись нарушает ограничения базы данных." }); }
        return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TRequest request)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        Apply(entity, request);
        var error = await validator.ValidateAsync(entity);
        if (error != null) return BadRequest(new { message = error });
        try { await repository.UpdateAsync(entity); }
        catch (DbUpdateException) { return Conflict(new { message = "Запись нарушает ограничения базы данных." }); }
        return Ok(entity);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        if (entity is Student student)
        {
            student.Status = StudentStatus.Expelled;
            student.DateOfExpulsion ??= DateTime.Today;
            await repository.UpdateAsync(entity);
        }
        else
        {
            try { await repository.DeleteAsync(entity); }
            catch (DbUpdateException) { return Conflict(new { message = "Удаление невозможно: запись используется в других данных." }); }
        }
        return NoContent();
    }
}
