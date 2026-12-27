using AGPTUG.Web.Infrastructure.Validations;

namespace AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Estudiantes;

public sealed class EstudianteUpdateRequestValidator : AbstractValidator<EstudianteUpdateRequestDto>
{
    public EstudianteUpdateRequestValidator()
    {
        RuleFor(x => x.Cedula).RequiredCedula();
        RuleFor(x => x.Nombres).RequiredText("Los nombres", 100);
        RuleFor(x => x.Apellidos).RequiredText("Los apellidos", 100);
        RuleFor(x => x.CorreoPersonal).RequiredEmail(150);
        RuleFor(x => x.CorreoEstudiantil).RequiredEmail(150);
        RuleFor(x => x.Telefono).RequiredPhone();
        RuleFor(x => x.CarreraId).PositiveId("La carrera");
    }
}
