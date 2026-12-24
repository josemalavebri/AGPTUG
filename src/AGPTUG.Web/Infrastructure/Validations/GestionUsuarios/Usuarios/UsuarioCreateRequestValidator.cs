using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioCreateRequestValidator : AbstractValidator<UsuarioCreateRequestDto>
{
    public UsuarioCreateRequestValidator()
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredText("Los nombres", 100);
        RuleFor(x => x.Apellidos).RequiredText("Los apellidos", 100);
        RuleFor(x => x.Correo).RequiredEmail(150);
        RuleFor(x => x.Telefono).OptionalText("El teléfono", 15);
        RuleFor(x => x.CarreraId).OptionalPositiveId("La carrera");
        RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña es obligatoria.");
        RuleFor(x => x.RolesIds).NotEmpty().WithMessage("Debe seleccionar al menos un rol.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten roles duplicados.");
        RuleForEach(x => x.RolesIds).GreaterThan(0)
            .WithMessage("El identificador del rol debe ser mayor que cero.");
    }
}
