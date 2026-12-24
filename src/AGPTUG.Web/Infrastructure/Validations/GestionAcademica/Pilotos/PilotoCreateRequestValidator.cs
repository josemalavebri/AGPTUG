using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Pilotos;

public sealed class PilotoCreateRequestValidator : AbstractValidator<PilotoCreateRequestDto>
{
    public PilotoCreateRequestValidator()
    {
        RuleFor(x => x.VersionPropuestaId).PositiveId("La versión de propuesta");
    }
}
