using AGPTUG.Models.GestionUsuarios.PerfilDocente.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilDocente;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionUsuarios.PerfilDocente;

public sealed class PerfilDocenteCreateRequestValidatorTests
{
    private static PerfilDocenteCreateRequestDto CrearSolicitudValida() => new()
    {
        PersonaId = 1,
        TituloTercerNivel = "Texto válido",
        TituloCuartoNivel = null,
        TipoTrabajoTitulacionId = 1,
        AreasConocimientoIds = [1],
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new PerfilDocenteCreateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_PersonaIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PersonaId = 0;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PersonaId" || error.PropertyName.StartsWith("PersonaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PersonaIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PersonaId = -1;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PersonaId" || error.PropertyName.StartsWith("PersonaId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PersonaIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.PersonaId = 1;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloTercerNivelNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = null!;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = "";
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = "   ";
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = new string('a', 200);
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloTercerNivelExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = new string('a', 201);
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloCuartoNivelNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = null!;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelVacio_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = "";
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelEspacios_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = "   ";
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = new string('a', 200);
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = new string('a', 201);
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloCuartoNivel" || error.PropertyName.StartsWith("TituloCuartoNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = 0;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TipoTrabajoTitulacionId" || error.PropertyName.StartsWith("TipoTrabajoTitulacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = -1;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TipoTrabajoTitulacionId" || error.PropertyName.StartsWith("TipoTrabajoTitulacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = 1;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = null!;
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [];
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [0];
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [-1];
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsDosElementos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [1, 2];
        var result = new PerfilDocenteCreateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
