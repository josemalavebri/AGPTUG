using AGPTUG.Models.GestionInvestigacion.TiposTrabajosTitulacion.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.TiposTrabajosTitulacion;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionInvestigacion.TiposTrabajosTitulacion;

public sealed class TipoTrabajoTitulacionCreateRequestValidatorTests
{
    private static TipoTrabajoTitulacionCreateRequestDto CrearSolicitudValida() => new()
    {
        Nombre = "Texto válido",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = null!;
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "";
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "   ";
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 100);
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 101);
        var result = new TipoTrabajoTitulacionCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }
}
