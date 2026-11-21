namespace AGPTUG.Web.Services.Auth;

public interface IWebAuthenticationService
{
    Task<AuthUserResponseDto> LoginAsync(AuthUserRequestDto dto);

    Task LogoutAsync();
}