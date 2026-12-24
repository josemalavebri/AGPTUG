using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

public sealed class ObservacionCreateRequestValidator : AbstractValidator<ObservacionCreateRequestDto>
{
    public ObservacionCreateRequestValidator()
    {
        RuleFor(x => x.RevisionId).PositiveId("La revisión");
        RuleFor(x => x.Contenido).RequiredText("El contenido", 4000);
    }
}
