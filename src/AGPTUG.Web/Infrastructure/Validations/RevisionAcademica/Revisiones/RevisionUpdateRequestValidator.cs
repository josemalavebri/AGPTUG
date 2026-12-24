using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

public sealed class RevisionUpdateRequestValidator : AbstractValidator<RevisionUpdateRequestDto>
{
    public RevisionUpdateRequestValidator()
    {
        RuleFor(x => x.EstadoRevisionId).PositiveId("El estado de revisión");
        RuleFor(x => x.EstadoAsignacionId).OptionalPositiveId("El estado de asignación");
        RuleFor(x => x.Observacion).RequiredText("La observación", 1000);
    }
}
