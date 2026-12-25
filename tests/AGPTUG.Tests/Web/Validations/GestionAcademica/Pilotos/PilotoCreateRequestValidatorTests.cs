using AGPTUG.Models.GestionAcademica.Pilotos;
using AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Pilotos;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionAcademica.Pilotos;

public sealed class PilotoCreateRequestValidatorTests
{
    private static PilotoCreateRequestDto CrearSolicitudValida() => new()
    {
        VersionPropuestaId = 1,
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new PilotoCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_VersionPropuestaIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = 0;
        var result = new PilotoCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "VersionPropuestaId" || error.PropertyName.StartsWith("VersionPropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_VersionPropuestaIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = -1;
        var result = new PilotoCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "VersionPropuestaId" || error.PropertyName.StartsWith("VersionPropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_VersionPropuestaIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = 1;
        var result = new PilotoCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
