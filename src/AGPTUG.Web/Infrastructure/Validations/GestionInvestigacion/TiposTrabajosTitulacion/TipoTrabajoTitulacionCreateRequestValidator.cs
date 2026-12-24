using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.TiposTrabajosTitulacion;

public sealed class TipoTrabajoTitulacionCreateRequestValidator : AbstractValidator<TipoTrabajoTitulacionCreateRequestDto>
{
    public TipoTrabajoTitulacionCreateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 100);
    }
}
