using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.AreasConocimiento;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionInvestigacion.AreasConocimiento;

public sealed class AreaConocimientoUpdateRequestValidatorTests
{
    private static AreaConocimientoUpdateRequestDto CrearSolicitudValida() => new()
    {
        Nombre = "Texto válido",
        Descripcion = "Descripción válida",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new AreaConocimientoUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_DescripcionObligatoria_ErrorDeCampo(string? descripcion)
    {
        var request = CrearSolicitudValida();
        request.Descripcion = descripcion!;

        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);

        Assert.Contains(result.Errors, error => error.PropertyName == "Descripcion");
    }

    [Theory]
    [InlineData(500, true)]
    [InlineData(501, false)]
    public void Validate_DescripcionLongitud(int length, bool valid)
    {
        var request = CrearSolicitudValida();
        request.Descripcion = new string('a', length);

        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Validate_NombreNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = null!;
        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "";
        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "   ";
        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 150);
        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 151);
        var result = new AreaConocimientoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }
}
