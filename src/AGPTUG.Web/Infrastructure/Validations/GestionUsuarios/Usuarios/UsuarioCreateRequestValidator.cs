namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioCreateRequestValidator : AbstractValidator<UsuarioCreateRequestDto>
{
    public UsuarioCreateRequestValidator(IUsuarioCreateValidationService? validationService = null)
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredPersonName("Los nombres");
        RuleFor(x => x.Apellidos).RequiredPersonName("Los apellidos");
        RuleFor(x => x.CorreoPersonal).RequiredEmail(150);
        RuleFor(x => x.CorreoInstitucional).MaximumLength(150).EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.CorreoInstitucional));
        RuleFor(x => x.Telefono).RequiredPhone();
        RuleFor(x => x.CarreraId).PositiveId("La carrera");
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.RolesIds).NotEmpty().WithMessage("Debe seleccionar al menos un rol.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten roles duplicados.");
        RuleForEach(x => x.RolesIds).GreaterThan(0)
            .WithMessage("El identificador del rol debe ser mayor que cero.");
        When(x => x.PerfilDocente is not null, () =>
            RuleFor(x => x.PerfilDocente!)
                .SetValidator(new UsuarioPerfilDocenteCreateRequestValidator()));
        if (validationService is not null)
        {
            RuleFor(x => x).CustomAsync(async (request, context, _) =>
            {
                var errors = await validationService.GetCreateErrorsAsync(request);
                foreach (var (field, messages) in errors)
                    foreach (var message in messages)
                        context.AddFailure(field, message);
            });
        }
    }
}
