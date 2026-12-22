namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

public interface IAuthRepository
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}