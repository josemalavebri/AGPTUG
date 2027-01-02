using AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.Investigaciones;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionInvestigacion.Investigaciones;

public sealed class LineaInvestigacionCreateRequestValidatorTests
{
    private static LineaInvestigacionCreateRequestDto CrearSolicitudValida() => new()
    {
        Nombre = "Texto válido",
        Descripcion = "Descripción válida",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new LineaInvestigacionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_DescripcionSinTexto_ErrorDeCampo(string? descripcion)
    {
        var request = CrearSolicitudValida();
        request.Descripcion = descripcion!;
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Descripcion));
    }

    [Fact]
    public void Validate_NombreNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = null!;
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "";
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "   ";
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 150);
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 151);
        var result = new LineaInvestigacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }
}
