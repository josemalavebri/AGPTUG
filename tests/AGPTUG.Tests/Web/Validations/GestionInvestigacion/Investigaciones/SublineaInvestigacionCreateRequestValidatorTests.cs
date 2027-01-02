using AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.Investigaciones;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionInvestigacion.Investigaciones;

public sealed class SublineaInvestigacionCreateRequestValidatorTests
{
    private static SublineaInvestigacionCreateRequestDto CrearSolicitudValida() => new()
    {
        Nombre = "Texto válido",
        Descripcion = "Descripción válida",
        LineaInvestigacionId = 1,
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = null!;
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "";
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "   ";
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 150);
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 151);
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DescripcionNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Descripcion = null!;
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Descripcion));
    }

    [Fact]
    public void Validate_DescripcionVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Descripcion = "";
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Descripcion));
    }

    [Fact]
    public void Validate_DescripcionEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Descripcion = "   ";
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Descripcion));
    }

    [Fact]
    public void Validate_DescripcionLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Descripcion = new string('a', 500);
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DescripcionExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Descripcion = new string('a', 501);
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Descripcion" || error.PropertyName.StartsWith("Descripcion[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_LineaInvestigacionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.LineaInvestigacionId = 0;
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "LineaInvestigacionId" || error.PropertyName.StartsWith("LineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_LineaInvestigacionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.LineaInvestigacionId = -1;
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "LineaInvestigacionId" || error.PropertyName.StartsWith("LineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_LineaInvestigacionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.LineaInvestigacionId = 1;
        var result = new SublineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
