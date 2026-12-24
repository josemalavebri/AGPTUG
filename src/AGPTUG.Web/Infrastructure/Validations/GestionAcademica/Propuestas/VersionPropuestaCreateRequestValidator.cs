using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

public sealed class VersionPropuestaCreateRequestValidator : AbstractValidator<VersionPropuestaCreateRequestDto>
{
    public VersionPropuestaCreateRequestValidator()
    {
        RuleFor(x => x.SublineaInvestigacionId).PositiveId("La sublínea de investigación");
        RuleFor(x => x.Titulo).RequiredText("El título", 250);
        RuleFor(x => x.ObjetivoGeneral).RequiredText("El objetivo general", 2000);
        RuleFor(x => x.ObjetivosEspecificos).RequiredText("Los objetivos específicos", 4000);
        RuleFor(x => x.Alcance).RequiredText("El alcance", 4000);
        RuleFor(x => x.Documento).OptionalText("El documento", 500);
    }
}
