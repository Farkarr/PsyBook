namespace PsyBook.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string Name { get; set; } = default!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
