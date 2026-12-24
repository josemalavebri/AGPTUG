using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.TiposTrabajosTitulacion;

public sealed class TipoTrabajoTitulacionUpdateRequestValidator : AbstractValidator<TipoTrabajoTitulacionUpdateRequestDto>
{
    public TipoTrabajoTitulacionUpdateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 100);
    }
}
