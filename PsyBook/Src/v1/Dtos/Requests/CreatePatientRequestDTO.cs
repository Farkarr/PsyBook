namespace PsyBook.Src.v1.Dtos;

public class CreatePatientRequestDTO
{
    public string Name { get; set; } = default!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
}
