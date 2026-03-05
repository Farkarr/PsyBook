using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PsyBook.Config;
using PsyBook.Models;
using PsyBook.Src.v1.Dtos;
using PsyBook.Src.v1.Dtos.Responses;
using PsyBook.Src.v1.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BC = BCrypt.Net.BCrypt;

namespace PsyBook.Src.v1.Services;

public class AuthService
{
    private readonly UserRepository _usersRepo;
    private readonly JWTOptions _jwt;

    public AuthService(UserRepository usersRepo, IOptions<JWTOptions> jwtOptions)
    {
        _usersRepo = usersRepo;
        _jwt = jwtOptions.Value;
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO login)
    {
        // 1) Validación mínima (lo fuerte puede ir en controller con ModelState/FluentValidation)
        var email = (login.Email ?? "").Trim();
        var name = (login.Name ?? "").Trim();

        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");
        if (string.IsNullOrWhiteSpace(login.Password)) throw new ArgumentException("Password is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        if (login.Password.Length < 8) throw new ArgumentException("Password must be at least 8 characters.");

        // 2) Unicidad
        if (await _usersRepo.EmailExistsAsync(email))
            throw new InvalidOperationException("Email already exists.");

        // 3) Hash de password (nunca guardar password plano)
        var passwordHash = BC.HashPassword(login.Password);

        // 4) Crear user
        var user = new User
        {
            Email = email,
            Name = name,
            PasswordHash = passwordHash,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _usersRepo.AddAsync(user);
        await _usersRepo.SaveChangesAsync();

        // 5) Emitir token
        return IssueToken(user);
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO dto)
    {
        var email = (dto.Email ?? "").Trim();
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");
        if (string.IsNullOrWhiteSpace(dto.Password)) throw new ArgumentException("Password is required.");

        // 1) Buscar usuario
        var user = await _usersRepo.GetByEmailAsync(email);
        if (user is null)
            throw new UnauthorizedAccessException("Invalid credentials.");

        // 2) Verificar password
        var validPassword = BC.Verify(dto.Password, user.PasswordHash);
        if (!validPassword)
            throw new UnauthorizedAccessException("Invalid credentials.");

        // 3) Emitir token
        return IssueToken(user);
    }

    private AuthResponseDTO IssueToken(User user)
    {
        var nowUtc = DateTime.UtcNow;
        var expiresUtc = nowUtc.AddMinutes(_jwt.ExpiresMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: nowUtc,
            expires: expiresUtc,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDTO
        {
            AccessToken = tokenString,
            ExpiresAtUtc = expiresUtc,
            UserId = user.Id,
            Email = user.Email,
            Name = user.Name
        };
    }
}
