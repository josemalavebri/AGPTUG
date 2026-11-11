using AGPTUG.Models.Auth;

namespace AGPTUG.Web.Interfaces;

public interface IWebAuthenticationService
{
    Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto);

    Task LogoutAsync();
}