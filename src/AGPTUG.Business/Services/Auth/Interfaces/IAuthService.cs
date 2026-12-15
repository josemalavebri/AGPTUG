namespace AGPTUG.Business.Services.Usuarios.Interfaces;

public interface IAuthService
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}
