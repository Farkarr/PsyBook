namespace PsyBook.Src.v1.Dtos;

public class UpdateSessionDTO
{
    public Guid PatientId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public string Status { get; set; } = default!;
    public string? Notes { get; set; }
}
