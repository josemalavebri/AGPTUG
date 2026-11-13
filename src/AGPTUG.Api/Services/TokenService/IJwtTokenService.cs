using System.Security.Claims;

namespace AGPTUG.Api.Services.TokenService;

public interface IJwtTokenService
{
    string GenerateToken(IEnumerable<Claim> claims);
}
