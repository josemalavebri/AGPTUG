namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.AreasConocimiento;

public sealed class AreaConocimientoUpdateRequestValidator : AbstractValidator<AreaConocimientoUpdateRequestDto>
{
    public AreaConocimientoUpdateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 150);
        RuleFor(x => x.Descripcion).RequiredText("La descripción", 500);
    }
}
