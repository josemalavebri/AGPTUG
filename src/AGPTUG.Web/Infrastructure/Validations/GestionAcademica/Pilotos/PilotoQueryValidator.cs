namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Pilotos;

public sealed class PilotoQueryValidator : AbstractValidator<PilotoQueryDto>
{
    public PilotoQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
    }
}
