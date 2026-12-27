using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
using AGPTUG.Models.GestionAcademica.Propuestas.Request;
using AGPTUG.Models.GestionAcademica.Propuestas.Response;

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

    [Fact]
    public void Create_RejectsPilotWithAntecedent()
    {
        Assert.Throws<BusinessException>(() => _validator.ValidateCreate(
            new PropuestaCreateRequestDto
            {
                EstudiantesIds = [1],
                SublineaInvestigacionId = 3,
                EsPiloto = true,
                PilotoId = 4
            }));
    }

    [Fact]
    public void Antecedent_RejectsInactiveOrExpiredPilot()
    {
        _validator.ValidatePilotoDisponible(true);
        Assert.Throws<BusinessException>(() =>
            _validator.ValidatePilotoDisponible(false));
    }

    [Fact]
    public void Delete_RejectsPilotWithDerivedProposals()
    {
        _validator.ValidateNoDerivedProposals(false);
        Assert.Throws<BusinessException>(() => _validator.ValidateNoDerivedProposals(true));
    }

    [Fact]
    public void Update_RejectsChangingPilotIdentity()
    {
        var propuesta = new PropuestaDetailResponseDto { EsPiloto = true };
        var request = new PropuestaUpdateRequestDto { EsPiloto = false };
        Assert.Throws<BusinessException>(() => _validator.ValidatePilotIdentityUnchanged(propuesta, request));
    }
}
