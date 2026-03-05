using Microsoft.EntityFrameworkCore;
using PsyBook.DBContext;
using PsyBook.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PsyBook.Repositories;

public class EFRepository<T> : IRepository<T> where T : class
{
    protected readonly PsyBookDbContext _db;

    public EFRepository(PsyBookDbContext db)
    {
        _db = db;
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        // Works if entity uses Guid Id named "Id"
        return await _db.Set<T>().FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<T>> ListAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken ct = default)
    {
        IQueryable<T> q = _db.Set<T>().AsNoTracking();

        if (predicate is not null)
            q = q.Where(predicate);

        return await q.ToListAsync(ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await _db.Set<T>().AddAsync(entity, ct);
    }

    public void Update(T entity)
    {
        _db.Set<T>().Update(entity);
    }

    public void Remove(T entity)
    {
        _db.Set<T>().Remove(entity);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}
