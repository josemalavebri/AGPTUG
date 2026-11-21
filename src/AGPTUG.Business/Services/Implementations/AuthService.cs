namespace AGPTUG.Business.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;

    public AuthService(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    public async Task<AuthUserResponseDto> LoginAsync(
        AuthUserRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Correo) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El correo y la contraseña son obligatorios."
            );
        }

        var correo = request.Correo.Trim();

        // Verificar las credenciales.
        var credencialesValidas =
            await _authRepository.VerifyCredentialsAsync(
                correo,
                request.Password
            );

        if (!credencialesValidas)
        {
            throw new BusinessException(
                ErrorCode.InvalidCredentials,
                "El correo o la contraseña son incorrectos."
            );
        }

        // Recuperar la información del usuario autenticado.
        var usuario = await _authRepository.GetAuthUserByCorreoAsync(
            correo
        );

        if (usuario is null)
        {
            throw new BusinessException(
                ErrorCode.InvalidCredentials,
                "El correo o la contraseña son incorrectos."
            );
        }

        return usuario;
    }
}