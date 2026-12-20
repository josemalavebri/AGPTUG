namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IAuthRepository
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}