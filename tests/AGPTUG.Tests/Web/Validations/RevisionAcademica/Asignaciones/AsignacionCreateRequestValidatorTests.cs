using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
using AGPTUG.Web.Infrastructure.Validations.RevisionAcademica.Asignaciones;

namespace AGPTUG.Tests.Unit.Web.Validations.RevisionAcademica.Asignaciones;

public sealed class AsignacionCreateRequestValidatorTests
{
    private static AsignacionCreateRequestDto CrearSolicitudValida() => new()
    {
        PropuestaId = 1,
        UsuarioId = 1,
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new AsignacionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_PropuestaIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PropuestaId = 0;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PropuestaId" || error.PropertyName.StartsWith("PropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PropuestaIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PropuestaId = -1;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PropuestaId" || error.PropertyName.StartsWith("PropuestaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PropuestaIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.PropuestaId = 1;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_UsuarioIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.UsuarioId = 0;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "UsuarioId" || error.PropertyName.StartsWith("UsuarioId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_UsuarioIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.UsuarioId = -1;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "UsuarioId" || error.PropertyName.StartsWith("UsuarioId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_UsuarioIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.UsuarioId = 1;
        var result = new AsignacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
