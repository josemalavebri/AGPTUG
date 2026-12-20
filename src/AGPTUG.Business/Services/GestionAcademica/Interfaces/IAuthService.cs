namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IAuthService
{
    Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password);

    Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador);
}
