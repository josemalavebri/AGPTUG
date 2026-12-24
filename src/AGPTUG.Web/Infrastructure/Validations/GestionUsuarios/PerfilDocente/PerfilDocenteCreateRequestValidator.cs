using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilDocente;

public sealed class PerfilDocenteCreateRequestValidator : AbstractValidator<PerfilDocenteCreateRequestDto>
{
    public PerfilDocenteCreateRequestValidator()
    {
        RuleFor(x => x.PersonaId).PositiveId("La persona");
        RuleFor(x => x.TituloTercerNivel).RequiredText("El título de tercer nivel", 200);
        RuleFor(x => x.TituloCuartoNivel).RequiredNullableText("El título de cuarto nivel", 200);
        RuleFor(x => x.TipoTrabajoTitulacionId).PositiveId("El tipo de trabajo de titulación");
        RuleForEach(x => x.AreasConocimientoIds).GreaterThan(0)
            .WithMessage("El identificador del área debe ser mayor que cero.");
    }
}
