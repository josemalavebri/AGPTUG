using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilUsuario;

public sealed class PerfilUsuarioPasswordUpdateRequestValidator : AbstractValidator<PerfilUsuarioPasswordUpdateRequestDto>
{
    public PerfilUsuarioPasswordUpdateRequestValidator()
    {
        RuleFor(x => x.ContrasenaActual).NotEmpty()
            .WithMessage("La contraseña actual es obligatoria.");
        RuleFor(x => x.NuevaContrasena).NotEmpty()
            .WithMessage("La nueva contraseña es obligatoria.");
        RuleFor(x => x.ConfirmarContrasena).NotEmpty()
            .WithMessage("La confirmación de la contraseña es obligatoria.")
            .Equal(x => x.NuevaContrasena)
            .WithMessage("La confirmación debe coincidir con la nueva contraseña.");
    }
}
