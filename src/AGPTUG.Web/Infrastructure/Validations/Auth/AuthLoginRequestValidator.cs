using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.Auth;

public sealed class AuthLoginRequestValidator : AbstractValidator<AuthLoginRequestDto>
{
    public AuthLoginRequestValidator()
    {
        RuleFor(x => x.Identificador).RequiredText("El identificador", 150);
        RuleFor(x => x.Password).RequiredText("La contraseña", 100);
    }
}
