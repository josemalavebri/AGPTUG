namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

public sealed class PropuestaUpdateRequestValidator : AbstractValidator<PropuestaUpdateRequestDto>
{
    public PropuestaUpdateRequestValidator()
    {
        RuleFor(x => x.EstudiantesIds).NotEmpty().WithMessage("Debe incluir al menos un estudiante.")
            .Must(ids => ids is not null && ids.Count <= 2)
            .WithMessage("Se permiten como máximo dos estudiantes.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten estudiantes duplicados.");
        RuleForEach(x => x.EstudiantesIds).GreaterThan(0)
            .WithMessage("El identificador del estudiante debe ser mayor que cero.");
        RuleFor(x => x.PropuestaPilotoAntecedenteId).OptionalPositiveId("El piloto");
        RuleFor(x => x.SublineaInvestigacionId).GreaterThan(0)
            .WithMessage("La sublínea de investigación es obligatoria.");
        RuleFor(x => x.DocenteAuspicia).NotNull().WithMessage("El docente auspiciante es obligatorio.")
            .MaximumLength(150).WithMessage("El docente auspiciante no puede superar los 150 caracteres.");
        RuleFor(x => x.DocenteAuspicia).NotEmpty()
            .When(x => x.TieneDocenteAuspiciante)
            .WithMessage("El nombre del docente auspiciante es obligatorio.");
        RuleFor(x => x.DocenteAuspicia).Must(nombre => nombre is null || !nombre.Any(char.IsDigit))
            .When(x => x.TieneDocenteAuspiciante)
            .WithMessage("El nombre del docente auspiciante no puede contener números.");
        RuleFor(x => x.NombreFci).OptionalText("El nombre FCI", 200);
        RuleFor(x => x.NombreFci).NotEmpty()
            .When(x => x.EsProyectoFci)
            .WithMessage("El nombre del proyecto FCI es obligatorio.");
        RuleFor(x => x.Titulo).RequiredText("El título", 250);
        RuleFor(x => x.ObjetivoGeneral).NotEmpty().WithMessage("El objetivo general es obligatorio.");
        RuleFor(x => x.ObjetivosEspecificos).NotEmpty().WithMessage("Los objetivos específicos son obligatorios.");
        RuleFor(x => x.Alcance).NotEmpty().WithMessage("El alcance es obligatorio.");
        RuleFor(x => x.Documento).OptionalText("El documento", 500);
    }
}
