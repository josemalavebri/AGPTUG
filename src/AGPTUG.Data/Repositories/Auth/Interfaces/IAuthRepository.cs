namespace AGPTUG.Data.Repositories.Auth.Interfaces;

public interface IAuthRepository
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}
