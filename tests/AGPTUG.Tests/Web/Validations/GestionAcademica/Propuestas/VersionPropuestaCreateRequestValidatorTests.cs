using AGPTUG.Models.GestionAcademica.Propuestas.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionAcademica.Propuestas;

public sealed class VersionPropuestaCreateRequestValidatorTests
{
    private static VersionPropuestaCreateRequestDto CrearSolicitudValida() => new()
    {
        SublineaInvestigacionId = 1,
        Titulo = "Texto válido",
        Documento = null,
        ObjetivoGeneral = "Texto válido",
        ObjetivosEspecificos = "Texto válido",
        Alcance = "Texto válido",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new VersionPropuestaCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = 0;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "SublineaInvestigacionId" || error.PropertyName.StartsWith("SublineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = -1;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "SublineaInvestigacionId" || error.PropertyName.StartsWith("SublineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = 1;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = null!;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = "";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = "   ";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Titulo = new string('a', 250);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = new string('a', 251);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DocumentoNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = null!;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoVacio_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = "";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoEspacios_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = "   ";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = new string('a', 500);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Documento = new string('a', 501);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Documento" || error.PropertyName.StartsWith("Documento[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = "";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = null!;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = "   ";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = new string('a', 10000);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = "";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = null!;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = "   ";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = new string('a', 10000);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_AlcanceVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = "";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = null!;
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = "   ";
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Alcance = new string('a', 10000);
        var result = new VersionPropuestaCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
