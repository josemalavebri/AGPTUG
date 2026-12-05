namespace AGPTUG.Web.Services.Auth;

public interface IWebAuthenticationService
{
    Task<AuthUserResponseDto> LoginAsync(AuthLoginRequestDto dto);

    Task LogoutAsync();
}