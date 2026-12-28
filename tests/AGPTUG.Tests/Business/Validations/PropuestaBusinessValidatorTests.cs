using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
using AGPTUG.Models.GestionAcademica.Propuestas.Request;
using AGPTUG.Models.GestionAcademica.Propuestas.Response;

namespace AGPTUG.Tests.Business.Validations;

public sealed class PropuestaBusinessValidatorTests
{
    private readonly PropuestaBusinessValidator _validator = new();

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
        Assert.Throws<BusinessException>(() => _validator.ValidatePilotoSinAntecedente(true, 4));
    }

    [Fact]
    public void ValidatePilotoAntecedente_AcceptsPilot()
    {
        _validator.ValidatePilotoAntecedente(true);
    }

    [Fact]
    public void ValidatePilotoAntecedente_RejectsNonPilot()
    {
        var error = Assert.Throws<BusinessException>(() => _validator.ValidatePilotoAntecedente(false));

        Assert.Equal("Una propuesta no puede tener de antecedente otra propuesta, solo una propuesta piloto", error.Message);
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
