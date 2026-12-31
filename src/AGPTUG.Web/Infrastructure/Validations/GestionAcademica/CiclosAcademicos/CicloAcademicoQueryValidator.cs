namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.CiclosAcademicos;

public sealed class CicloAcademicoQueryValidator : AbstractValidator<CicloAcademicoQueryDto>
{
    public CicloAcademicoQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
    }
}
