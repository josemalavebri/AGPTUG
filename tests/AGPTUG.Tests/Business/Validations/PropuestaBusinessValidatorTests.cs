using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
using AGPTUG.Models.GestionAcademica.Propuestas.Request;

namespace AGPTUG.Tests.Business.Validations;

public sealed class PropuestaBusinessValidatorTests
{
    private readonly PropuestaBusinessValidator _validator = new();

    [Fact]
    public void Create_AcceptsTwoDistinctStudents()
    {
        _validator.ValidateCreate(new PropuestaCreateRequestDto
        {
            EstudiantesIds = [1, 2],
            SublineaInvestigacionId = 3
        });
    }

    [Fact]
    public void Create_RejectsRepeatedStudent()
    {
        Assert.Throws<BusinessException>(() => _validator.ValidateCreate(
            new PropuestaCreateRequestDto
            {
                EstudiantesIds = [1, 1],
                SublineaInvestigacionId = 3
            }));
    }

    [Fact]
    public void StudentParticipation_RejectsExistingParticipation()
    {
        Assert.Throws<BusinessException>(() =>
            _validator.ValidateEstudianteDisponible(true));
    }

    [Fact]
    public void CurrentCycle_RejectsMissingCycle()
    {
        Assert.Throws<BusinessException>(() =>
            _validator.ValidateCicloVigente(false));
    }
}
