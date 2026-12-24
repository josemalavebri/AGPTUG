using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

public sealed class RevisionCreateRequestValidator : AbstractValidator<RevisionCreateRequestDto>
{
    public RevisionCreateRequestValidator()
    {
        RuleFor(x => x.VersionPropuestaId).PositiveId("La versión de propuesta");
        RuleFor(x => x.EstadoRevisionId).PositiveId("El estado de revisión");
        RuleFor(x => x.Observacion).RequiredText("La observación", 1000);
    }
}
