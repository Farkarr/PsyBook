using Microsoft.EntityFrameworkCore;
using PsyBook.DBContext;
using PsyBook.Models;
using PsyBook.Repositories;

namespace PsyBook.Src.v1.Repositories;

public class UserRepository : EFRepository<User>
{
    public UserRepository(PsyBookDbContext db) : base(db) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Users.AsNoTracking().AnyAsync(u => u.Email.ToLower() == normalized, ct);
    }
}
