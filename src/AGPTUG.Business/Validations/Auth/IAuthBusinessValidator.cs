namespace AGPTUG.Business.Validations.Auth;

public interface IAuthBusinessValidator
{
    void ValidateCredentials( string identificador, string password);
    void ValidateCredentialsResult(bool valid);
    void ValidateAuthUser(AuthUserResponseDto? user);
}
