using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PsyBook.Src.v1.Services;

public class UserService
{
    private readonly IHttpContextAccessor _http;

    public UserService(IHttpContextAccessor http)
    {
        _http = http;
    }

    public Guid GetUserId()
    {
        var user = _http.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("User is not authenticated.");

        // En nuestro token usamos sub = user.Id
        var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                  ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var userId))
            throw new UnauthorizedAccessException("Invalid token: missing user id.");

        return userId;
    }
}
