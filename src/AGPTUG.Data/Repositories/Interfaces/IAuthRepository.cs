namespace AGPTUG.Data.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<bool> VerifyCredentialsAsync(
        string correo,
        string password
    );

    Task<AuthUserResponseDto?> GetAuthUserByCorreoAsync(
        string correo
    );
}