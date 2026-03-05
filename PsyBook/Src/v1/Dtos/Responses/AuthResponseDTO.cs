namespace PsyBook.Src.v1.Dtos.Responses;

public class AuthResponseDTO
{
    public string AccessToken { get; set; } = default!;
    public DateTime ExpiresAtUtc { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
}
