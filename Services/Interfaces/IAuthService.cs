using AGPTUG.Models.Auth.Response;

namespace AGPTUG.Business.Services.Interfaces;

public interface IAuthService
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}
