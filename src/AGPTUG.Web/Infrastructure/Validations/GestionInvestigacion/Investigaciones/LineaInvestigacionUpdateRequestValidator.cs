using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.Investigaciones;

public sealed class LineaInvestigacionUpdateRequestValidator : AbstractValidator<LineaInvestigacionUpdateRequestDto>
{
    public LineaInvestigacionUpdateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 150);
        RuleFor(x => x.Descripcion).OptionalText("La descripción", 500);
    }
}
