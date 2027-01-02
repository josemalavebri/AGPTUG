using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionAcademica.Estudiantes;

namespace AGPTUG.Tests.Business.Validations;

public sealed class EstudiantesBusinessValidatorTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ValidatePersonIsNotUser_CuandoExisteUsuario_RechazaRegistro(bool exists)
    {
        var validator = new EstudiantesBusinessValidator();
        if (exists)
            Assert.Throws<BusinessException>(() => validator.ValidatePersonIsNotUser(exists));
        else
            validator.ValidatePersonIsNotUser(exists);
    }
}
