using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilUsuario;

public sealed class PerfilUsuarioUpdateRequestValidator : AbstractValidator<PerfilUsuarioUpdateRequestDto>
{
    public PerfilUsuarioUpdateRequestValidator()
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredText("Los nombres", 100);
        RuleFor(x => x.Apellidos).RequiredText("Los apellidos", 100);
        RuleFor(x => x.Correo).RequiredEmail(150);
        RuleFor(x => x.Telefono).RequiredText("El teléfono", 15);
        RuleFor(x => x.TituloTercerNivel).RequiredText("El título de tercer nivel", 200);
        RuleFor(x => x.TituloCuartoNivel).RequiredText("El título de cuarto nivel", 200);
        RuleFor(x => x.TipoTrabajoTitulacionId).PositiveId("El tipo de trabajo de titulación");
        RuleForEach(x => x.AreasConocimientoIds).GreaterThan(0)
            .WithMessage("El identificador del área debe ser mayor que cero.");
    }
}
