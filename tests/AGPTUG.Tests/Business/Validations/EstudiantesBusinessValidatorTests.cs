using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionAcademica.Estudiantes;
using AGPTUG.Models.GestionAcademica.Estudiantes.Request;

namespace AGPTUG.Tests.Business.Validations;

public sealed class EstudiantesBusinessValidatorTests
{
    [Fact]
    public void Create_RequiresBothEmails()
    {
        var validator = new EstudiantesBusinessValidator();
        Assert.Throws<BusinessException>(() => validator.ValidateCreate(new EstudianteCreateRequestDto
        {
            CorreoPersonal = "personal@example.test"
        }));
        validator.ValidateCreate(new EstudianteCreateRequestDto
        {
            CorreoPersonal = "personal@example.test",
            CorreoEstudiantil = "estudiante@example.test"
        });
    }

    [Fact]
    public void Update_RequiresBothEmails()
    {
        var validator = new EstudiantesBusinessValidator();
        Assert.Throws<BusinessException>(() => validator.ValidateUpdate(new EstudianteUpdateRequestDto
        {
            CorreoEstudiantil = "estudiante@example.test"
        }));
    }
}
