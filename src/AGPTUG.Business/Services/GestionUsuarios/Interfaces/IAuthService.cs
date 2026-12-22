namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IAuthService
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}
