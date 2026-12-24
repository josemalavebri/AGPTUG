using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Asignaciones;

public sealed class AsignacionCreateRequestValidator : AbstractValidator<AsignacionCreateRequestDto>
{
    public AsignacionCreateRequestValidator()
    {
        RuleFor(x => x.PropuestaId).PositiveId("La propuesta");
        RuleFor(x => x.UsuarioId).PositiveId("El usuario");
    }
}
