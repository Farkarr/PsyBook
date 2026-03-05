namespace PsyBook.Src.v1.Dtos;

public class RegisterRequestDTO
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}
