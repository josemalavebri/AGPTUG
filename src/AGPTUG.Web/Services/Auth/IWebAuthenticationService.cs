namespace AGPTUG.Web.Services.Auth;

public interface IWebAuthenticationService
{
    Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto);

    Task LogoutAsync();
}