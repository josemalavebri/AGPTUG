namespace AGPTUG.Business.Services.Interfaces;

public interface IAuthService
{
    Task<AuthUserResponseDto> LoginAsync(AuthUserRequestDto request);
}