using Microsoft.EntityFrameworkCore;
using PsyBook.Models;

namespace PsyBook.DBContext;

public class PsyBookDbContext : DbContext
{
    public PsyBookDbContext(DbContextOptions<PsyBookDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // USERS
        modelBuilder.Entity<User>(b =>
        {
            b.ToTable("users");
            b.HasKey(x => x.Id);

            b.Property(x => x.Email)
                .HasMaxLength(320)
                .IsRequired();

            b.HasIndex(x => x.Email).IsUnique();

            b.Property(x => x.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            b.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();
        });

        // PATIENTS
        modelBuilder.Entity<Patient>(b =>
        {
            b.ToTable("patients");
            b.HasKey(x => x.Id);

            b.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            b.Property(x => x.Email)
                .HasMaxLength(320);

            b.Property(x => x.Phone)
                .HasMaxLength(50);

            b.Property(x => x.Notes)
                .HasMaxLength(8000);

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();

            // Relationships
            b.HasOne(x => x.User)
                .WithMany(u => u.Patients)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Helpful index for listing patients by therapist
            b.HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        });

        // SESSIONS
        modelBuilder.Entity<Session>(b =>
        {
            b.ToTable("sessions");
            b.HasKey(x => x.Id);

            b.Property(x => x.StartTimeUtc)
                .IsRequired();

            b.Property(x => x.EndTimeUtc)
                .IsRequired();

            b.Property(x => x.Status)
                .IsRequired();

            b.Property(x => x.Notes)
                .HasMaxLength(12000);

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();

            // Relationships
            b.HasOne(x => x.User)
                .WithMany(u => u.Sessions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Patient)
                .WithMany(p => p.Sessions)
                .HasForeignKey(x => x.PatientId)
                // Restrict para evitar borrar pacientes con sesiones sin querer
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes for calendar queries
            b.HasIndex(x => new { x.UserId, x.StartTimeUtc });
            b.HasIndex(x => new { x.PatientId, x.StartTimeUtc });
        });
    }
}