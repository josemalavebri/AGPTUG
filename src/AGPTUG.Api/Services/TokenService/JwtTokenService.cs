using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AGPTUG.Api.Services.TokenService;

public sealed class JwtTokenService(
    IConfiguration configuration) : IJwtTokenService
{
    private readonly string _issuer =
        configuration["Jwt:Issuer"]
        ?? throw new InvalidOperationException(
            "Jwt:Issuer no está configurado.");

    private readonly string _audience =
        configuration["Jwt:Audience"]
        ?? throw new InvalidOperationException(
            "Jwt:Audience no está configurado.");

    private readonly int _expirationMinutes =
        configuration.GetValue<int>("Jwt:ExpirationMinutes");

    private readonly SymmetricSecurityKey _securityKey =
        CreateSecurityKey(configuration);

    private static SymmetricSecurityKey CreateSecurityKey(
        IConfiguration configuration)
    {
        var secret = configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException(
                "Jwt:SecretKey no está configurado.");

        var keyBytes = Encoding.UTF8.GetBytes(secret);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "La clave JWT debe tener al menos 256 bits.");
        }

        return new SymmetricSecurityKey(keyBytes);
    }

    public string GenerateToken(IEnumerable<Claim> claims)
    {
        if (_expirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "Jwt:ExpirationMinutes debe ser mayor que cero.");
        }

        var now = DateTime.UtcNow;

        var credentials = new SigningCredentials(
            _securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_expirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}