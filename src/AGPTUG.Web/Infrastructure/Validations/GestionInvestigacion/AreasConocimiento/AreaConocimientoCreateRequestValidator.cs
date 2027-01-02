namespace AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.AreasConocimiento;

public sealed class AreaConocimientoCreateRequestValidator : AbstractValidator<AreaConocimientoCreateRequestDto>
{
    public AreaConocimientoCreateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 150);
        RuleFor(x => x.Descripcion).RequiredText("La descripción", 500);
    }
}
