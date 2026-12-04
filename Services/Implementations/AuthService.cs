using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Auth.Response;

namespace AGPTUG.Business.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly AuthBusinessValidator _validator;

    public AuthService(
        IAuthRepository authRepository,
        AuthBusinessValidator validator)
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
