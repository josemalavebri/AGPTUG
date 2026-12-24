using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.Investigaciones;

public sealed class SublineaInvestigacionUpdateRequestValidator : AbstractValidator<SublineaInvestigacionUpdateRequestDto>
{
    public SublineaInvestigacionUpdateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 150);
        RuleFor(x => x.Descripcion).OptionalText("La descripción", 500);
        RuleFor(x => x.LineaInvestigacionId).PositiveId("La línea de investigación");
    }
}
