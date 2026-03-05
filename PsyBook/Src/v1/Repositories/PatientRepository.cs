using Microsoft.EntityFrameworkCore;
using PsyBook.DBContext;
using PsyBook.Models;
using PsyBook.Repositories;

namespace PsyBook.Src.v1.Repositories;

public class PatientRepository : EFRepository<Patient>
{
    public PatientRepository(PsyBookDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Patient>> ListByUserAsync(Guid userId, CancellationToken ct = default)
    {
        return await _db.Patients
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public Task<Patient?> GetByUserNoTrackingAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        return _db.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct);
    }

    public Task<Patient?> GetByUserAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        return _db.Patients.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct);
    }
}
