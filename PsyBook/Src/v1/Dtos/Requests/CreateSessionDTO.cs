namespace PsyBook.Src.v1.Dtos;

public class CreateSessionDTO
{
    public Guid PatientId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
}
