using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

public sealed class VersionPropuestaCreateRequestValidator : AbstractValidator<VersionPropuestaCreateRequestDto>
{
    public VersionPropuestaCreateRequestValidator()
    {
        RuleFor(x => x.SublineaInvestigacionId).PositiveId("La sublínea de investigación");
        RuleFor(x => x.Titulo).RequiredText("El título", 250);
        RuleFor(x => x.ObjetivoGeneral).NotEmpty().WithMessage("El objetivo general es obligatorio.");
        RuleFor(x => x.ObjetivosEspecificos).NotEmpty().WithMessage("Los objetivos específicos son obligatorios.");
        RuleFor(x => x.Alcance).NotEmpty().WithMessage("El alcance es obligatorio.");
        RuleFor(x => x.Documento).OptionalText("El documento", 500);
    }
}
