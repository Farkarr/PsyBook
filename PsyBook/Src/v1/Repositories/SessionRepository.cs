using Microsoft.EntityFrameworkCore;
using PsyBook.DBContext;
using PsyBook.Models;
using PsyBook.Repositories;

namespace PsyBook.Src.v1.Repositories;

public class SessionRepository : EFRepository<Session>
{
    public SessionRepository(PsyBookDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Session>> ListByUserAsync(Guid userId, CancellationToken ct = default)
    {
        return await _db.Sessions
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartTimeUtc)
            .Include(s => s.Patient) // útil para listar mostrando nombre paciente
            .ToListAsync(ct);
    }

    public Task<Session?> GetByUserNoTrackingAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        return _db.Sessions
            .AsNoTracking()
            .Include(s => s.Patient)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);
    }

    public Task<Session?> GetByUserAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        return _db.Sessions
            .Include(s => s.Patient)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);
    }

    public async Task<IReadOnlyList<Session>> ListByUserAndRangeAsync(
        Guid userId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken ct = default)
    {
        return await _db.Sessions
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.StartTimeUtc >= fromUtc && s.StartTimeUtc < toUtc)
            .OrderBy(s => s.StartTimeUtc)
            .Include(s => s.Patient)
            .ToListAsync(ct);
    }
}