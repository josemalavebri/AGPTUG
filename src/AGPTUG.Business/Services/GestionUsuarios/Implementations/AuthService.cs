namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IAuthBusinessValidator _validator;

    public AuthService(
        IAuthRepository authRepository,
        IAuthBusinessValidator validator)
    {
        _authRepository = authRepository;
        _validator = validator;
    }

    public async Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password)
    {
        _validator.ValidateCredentials(identificador, password);

        var valid = await _authRepository.VerifyCredentialsAsync(
            identificador,
            password);

        _validator.ValidateCredentialsResult(valid);

        return valid;
    }

    public async Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador)
    {
        var user = await _authRepository.GetAuthUserByIdentificadorAsync(
            identificador);

        _validator.ValidateAuthUser(user);

        return user;
    }
}
