using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;

namespace AGPTUG.Tests.Business.Validations;

public sealed class AsignacionesBusinessValidatorTests
{
    private readonly AsignacionesBusinessValidator _validator = new();

    [Fact]
    public void ActiveReviewer_AllowsAssignment()
    {
        _validator.ValidatePropuestaExists(true);
        _validator.ValidateNoAsignacion(false);
        _validator.ValidateUsuarioExists(true);
        _validator.ValidateRevisorActivo(true);
    }

    [Fact]
    public void DuplicateAssignment_RejectsCreation()
    {
        Assert.Throws<BusinessException>(() =>
            _validator.ValidateNoAsignacion(true));
    }

    [Fact]
    public void InactiveReviewer_RejectsCreation()
    {
        Assert.Throws<BusinessException>(() =>
            _validator.ValidateRevisorActivo(false));
    }
}
