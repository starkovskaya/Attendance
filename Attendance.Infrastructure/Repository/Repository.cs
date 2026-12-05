using Attendance.Domain;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Repository;

public class Repository<T>(AttendanceDbContext db) : IRepository<T> where T : Entity
{
    public Task<List<T>> GetAllAsync() => db.Set<T>().OrderBy(x => x.Id).ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await db.Set<T>().FindAsync(id);
    public async Task AddAsync(T entity) { db.Set<T>().Add(entity); await db.SaveChangesAsync(); }
    public async Task UpdateAsync(T entity) { db.Set<T>().Update(entity); await db.SaveChangesAsync(); }
    public async Task DeleteAsync(T entity) { db.Set<T>().Remove(entity); await db.SaveChangesAsync(); }
}
