using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioCreateRequestValidator : AbstractValidator<UsuarioCreateRequestDto>
{
    public UsuarioCreateRequestValidator()
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredPersonName("Los nombres");
        RuleFor(x => x.Apellidos).RequiredPersonName("Los apellidos");
        RuleFor(x => x.CorreoPersonal).RequiredEmail(150);
        RuleFor(x => x.CorreoEstudiantil).MaximumLength(150).EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.CorreoEstudiantil));
        RuleFor(x => x.Telefono).RequiredPhone();
        RuleFor(x => x.CarreraId).PositiveId("La carrera");
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.RolesIds).NotEmpty().WithMessage("Debe seleccionar al menos un rol.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten roles duplicados.");
        RuleForEach(x => x.RolesIds).GreaterThan(0)
            .WithMessage("El identificador del rol debe ser mayor que cero.");
    }
}
