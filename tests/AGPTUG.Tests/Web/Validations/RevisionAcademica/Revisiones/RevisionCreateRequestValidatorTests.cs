using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
using AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

namespace AGPTUG.Tests.Unit.Web.Validations.RevisionAcademica.Revisiones;

public sealed class RevisionCreateRequestValidatorTests
{
    private static RevisionCreateRequestDto CrearSolicitudValida() => new()
    {
        EstadoRevisionId = 1,
        Observacion = "Texto válido",
        VersionPropuestaId = 1,
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new RevisionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_EstadoRevisionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstadoRevisionId = 0;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstadoRevisionId" || error.PropertyName.StartsWith("EstadoRevisionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstadoRevisionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstadoRevisionId = -1;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstadoRevisionId" || error.PropertyName.StartsWith("EstadoRevisionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstadoRevisionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.EstadoRevisionId = 1;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ObservacionNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Observacion = null!;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Observacion" || error.PropertyName.StartsWith("Observacion[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObservacionVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Observacion = "";
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Observacion" || error.PropertyName.StartsWith("Observacion[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObservacionEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Observacion = "   ";
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Observacion" || error.PropertyName.StartsWith("Observacion[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObservacionLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Observacion = new string('a', 1000);
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ObservacionExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Observacion = new string('a', 1001);
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Observacion" || error.PropertyName.StartsWith("Observacion[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_VersionPropuestaIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = 0;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "VersionPropuestaId" || error.PropertyName.StartsWith("VersionPropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_VersionPropuestaIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = -1;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "VersionPropuestaId" || error.PropertyName.StartsWith("VersionPropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_VersionPropuestaIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.VersionPropuestaId = 1;
        var result = new RevisionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
