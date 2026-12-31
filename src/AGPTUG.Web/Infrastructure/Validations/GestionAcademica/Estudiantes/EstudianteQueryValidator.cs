namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Estudiantes;

public sealed class EstudianteQueryValidator : AbstractValidator<EstudianteQueryDto>
{
    public EstudianteQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
    }
}
