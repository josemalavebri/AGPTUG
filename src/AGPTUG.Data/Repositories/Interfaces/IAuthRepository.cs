using AGPTUG.Models.Auth.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}