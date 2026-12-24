using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.CiclosAcademicos;

public sealed class CicloAcademicoUpdateRequestValidator : AbstractValidator<CicloAcademicoUpdateRequestDto>
{
    public CicloAcademicoUpdateRequestValidator()
    {
        RuleFor(x => x.Nombre).RequiredText("El nombre", 100);
        RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("La fecha de inicio es obligatoria.");
        RuleFor(x => x.FechaFin).NotEmpty().WithMessage("La fecha de fin es obligatoria.")
            .GreaterThanOrEqualTo(x => x.FechaInicio)
            .WithMessage("La fecha de fin no puede ser anterior a la fecha de inicio.");
        RuleFor(x => x.EstadoCicloId).PositiveId("El estado del ciclo");
    }
}
