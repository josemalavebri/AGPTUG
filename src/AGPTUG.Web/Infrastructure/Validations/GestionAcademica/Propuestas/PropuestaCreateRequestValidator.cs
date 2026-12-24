using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

public sealed class PropuestaCreateRequestValidator : AbstractValidator<PropuestaCreateRequestDto>
{
    public PropuestaCreateRequestValidator()
    {
        RuleFor(x => x.EstudiantesIds).NotEmpty().WithMessage("Debe incluir al menos un estudiante.")
            .Must(ids => ids is not null && ids.Count <= 2)
            .WithMessage("Se permiten como máximo dos estudiantes.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten estudiantes duplicados.");
        RuleForEach(x => x.EstudiantesIds).GreaterThan(0)
            .WithMessage("El identificador del estudiante debe ser mayor que cero.");
        RuleFor(x => x.PilotoId).OptionalPositiveId("El piloto");
        RuleFor(x => x.SublineaInvestigacionId).PositiveId("La sublínea de investigación");
        RuleFor(x => x.DocenteAuspicia).NotNull().WithMessage("El docente auspiciante es obligatorio.")
            .MaximumLength(150).WithMessage("El docente auspiciante no puede superar los 150 caracteres.");
        RuleFor(x => x.NombreFci).OptionalText("El nombre FCI", 200);
        RuleFor(x => x.Titulo).RequiredText("El título", 250);
        RuleFor(x => x.ObjetivoGeneral).RequiredText("El objetivo general", 2000);
        RuleFor(x => x.ObjetivosEspecificos).RequiredText("Los objetivos específicos", 4000);
        RuleFor(x => x.Alcance).RequiredText("El alcance", 4000);
        RuleFor(x => x.Documento).OptionalText("El documento", 500);
    }
}
