using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
using AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Revisiones;

namespace AGPTUG.Tests.Unit.Web.Validations.RevisionAcademica.Revisiones;

public sealed class ObservacionCreateRequestValidatorTests
{
    private static ObservacionCreateRequestDto CrearSolicitudValida() => new()
    {
        RevisionId = 1,
        Contenido = "Texto válido",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new ObservacionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_RevisionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RevisionId = 0;
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RevisionId" || error.PropertyName.StartsWith("RevisionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RevisionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RevisionId = -1;
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RevisionId" || error.PropertyName.StartsWith("RevisionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RevisionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.RevisionId = 1;
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ContenidoNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Contenido = null!;
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Contenido" || error.PropertyName.StartsWith("Contenido[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ContenidoVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Contenido = "";
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Contenido" || error.PropertyName.StartsWith("Contenido[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ContenidoEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Contenido = "   ";
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Contenido" || error.PropertyName.StartsWith("Contenido[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ContenidoLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Contenido = new string('a', 4000);
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ContenidoExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Contenido = new string('a', 4001);
        var result = new ObservacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Contenido" || error.PropertyName.StartsWith("Contenido[", StringComparison.Ordinal));
    }
}
