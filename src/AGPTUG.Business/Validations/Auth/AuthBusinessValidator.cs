namespace AGPTUG.Business.Validations.Auth;

public class AuthBusinessValidator
{
    public void ValidateCredentials(
        string identificador,
        string password)
    {
        // Validar que el identificador y la contraseña estén informados.
    }

    public void ValidateCredentialsResult(bool valid)
    {
        // Validar el resultado de la verificación de credenciales.
    }

    public void ValidateAuthUser(AuthUserResponseDto? user)
    {
        // Validar que el usuario exista y esté habilitado para autenticarse.
    }
}
