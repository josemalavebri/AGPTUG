using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionAcademica.CiclosAcademicos;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionAcademica.CiclosAcademicos;

public sealed class CicloAcademicoUpdateRequestValidatorTests
{
    private static CicloAcademicoUpdateRequestDto CrearSolicitudValida() => new()
    {
        Nombre = "Texto válido",
        EstadoCicloId = 1,
        FechaInicio = new DateOnly(2026, 1, 1),
        FechaFin = new DateOnly(2026, 1, 2),
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new CicloAcademicoUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = null!;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "";
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = "   ";
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 100);
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombre = new string('a', 101);
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre" || error.PropertyName.StartsWith("Nombre[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstadoCicloIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstadoCicloId = 0;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstadoCicloId" || error.PropertyName.StartsWith("EstadoCicloId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstadoCicloIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstadoCicloId = -1;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstadoCicloId" || error.PropertyName.StartsWith("EstadoCicloId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstadoCicloIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.EstadoCicloId = 1;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_FechaInicioSinFecha_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.FechaInicio = default;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "FechaInicio" || error.PropertyName.StartsWith("FechaInicio[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_FechaFinSinFecha_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.FechaFin = default;
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "FechaFin" || error.PropertyName.StartsWith("FechaFin[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_FechaFinIgualInicio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.FechaFin = new DateOnly(2026, 1, 1);
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "FechaFin" || error.PropertyName.StartsWith("FechaFin[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_FechaFinAnteriorInicio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.FechaFin = new DateOnly(2025, 12, 31);
        var result = new CicloAcademicoUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "FechaFin" || error.PropertyName.StartsWith("FechaFin[", StringComparison.Ordinal));
    }
}
