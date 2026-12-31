namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

public sealed class PropuestaQueryValidator : AbstractValidator<PropuestaQueryDto>
{
    public PropuestaQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
    }
}
