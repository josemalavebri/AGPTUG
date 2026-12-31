namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

public sealed class RevisionQueryValidator : AbstractValidator<RevisionQueryDto>
{
    public RevisionQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
        RuleFor(x => x.AsignacionId).OptionalPositiveId("La asignación");
        RuleFor(x => x.VersionPropuestaId).OptionalPositiveId("La versión de propuesta");
        RuleFor(x => x.EstadoRevisionId).OptionalPositiveId("El estado de revisión");
    }
}
