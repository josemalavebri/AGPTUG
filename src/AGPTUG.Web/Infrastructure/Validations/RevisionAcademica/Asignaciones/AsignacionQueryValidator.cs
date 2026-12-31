namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Asignaciones;

public sealed class AsignacionQueryValidator : AbstractValidator<AsignacionQueryDto>
{
    public AsignacionQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
        RuleFor(x => x.UsuarioId).OptionalPositiveId("El usuario");
        RuleFor(x => x.EstadoAsignacionId).OptionalPositiveId("El estado de asignación");
        RuleFor(x => x.CicloAcademicoId).OptionalPositiveId("El ciclo académico");
    }
}
