using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilUsuario;

public sealed class PerfilUsuarioUpdateRequestValidator : AbstractValidator<PerfilUsuarioUpdateRequestDto>
{
    public PerfilUsuarioUpdateRequestValidator()
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredPersonName("Los nombres");
        RuleFor(x => x.Apellidos).RequiredPersonName("Los apellidos");
        RuleFor(x => x.CorreoPersonal).RequiredEmail(150);
        RuleFor(x => x.CorreoEstudiantil).MaximumLength(150).EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.CorreoEstudiantil));
        RuleFor(x => x.Telefono).RequiredPhone();
        RuleFor(x => x.TituloTercerNivel).RequiredText("El título de tercer nivel", 200)
            .When(x => x.TienePerfilDocente);
        RuleFor(x => x.TituloCuartoNivel).OptionalText("El título de cuarto nivel", 200);
        RuleFor(x => x.TipoTrabajoTitulacionId).PositiveId("El tipo de trabajo de titulación")
            .When(x => x.TienePerfilDocente);
        RuleForEach(x => x.AreasConocimientoIds).GreaterThan(0)
            .WithMessage("El identificador del área debe ser mayor que cero.");
        RuleFor(x => x.AreasConocimientoIds).NotEmpty()
            .WithMessage("Debe seleccionar al menos un área de conocimiento.")
            .When(x => x.TienePerfilDocente);
    }
}
