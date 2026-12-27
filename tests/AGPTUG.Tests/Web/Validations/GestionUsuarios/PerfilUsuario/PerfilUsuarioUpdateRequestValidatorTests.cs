using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilUsuario;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionUsuarios.PerfilUsuario;

public sealed class PerfilUsuarioUpdateRequestValidatorTests
{
    private static PerfilUsuarioUpdateRequestDto CrearSolicitudValida() => new()
    {
        TienePerfilDocente = true,
        Cedula = "0912345678",
        Nombres = "Texto válido",
        Apellidos = "Texto válido",
        CorreoPersonal = "persona@example.test",
        Telefono = "0912345678",
        TituloTercerNivel = "Texto válido",
        TituloCuartoNivel = null,
        TipoTrabajoTitulacionId = 1,
        AreasConocimientoIds = [1],
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_SinPerfilDocente_AceptaDatosPersonales()
    {
        var request = CrearSolicitudValida();
        request.TienePerfilDocente = false;
        request.TituloTercerNivel = string.Empty;
        request.TipoTrabajoTitulacionId = 0;
        request.AreasConocimientoIds = [];

        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);

        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CedulaNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaCorto_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "123456789";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaLargo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "12345678901";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaLetras_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "123456789a";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Cedula" || error.PropertyName.StartsWith("Cedula[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CedulaDiezDigitos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Cedula = "0912345678";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = new string('a', 100);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = new string('a', 101);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresConNumeros_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "Ana123";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresConSimbolos_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "Ana@";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresAcentos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "María José";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresApostrofe_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "D'Angelo";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = new string('a', 100);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = new string('a', 101);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosConNumeros_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "Ana123";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosConSimbolos_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "Ana@";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosAcentos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "María José";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosApostrofe_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "D'Angelo";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CorreoNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoSinArroba_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "correo-invalido";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = new string('a', 137) + "@example.test";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CorreoExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = new string('a', 138) + "@example.test";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoCorto_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "123456789";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoLargo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "12345678901";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoLetras_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "123456789a";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoDiezDigitos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "0912345678";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloTercerNivelNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloTercerNivelLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = new string('a', 200);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloTercerNivelExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloTercerNivel = new string('a', 201);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloTercerNivel" || error.PropertyName.StartsWith("TituloTercerNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloCuartoNivelNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelVacio_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = "";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelEspacios_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = "   ";
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = new string('a', 200);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloCuartoNivelExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TituloCuartoNivel = new string('a', 201);
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TituloCuartoNivel" || error.PropertyName.StartsWith("TituloCuartoNivel[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = 0;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TipoTrabajoTitulacionId" || error.PropertyName.StartsWith("TipoTrabajoTitulacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = -1;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "TipoTrabajoTitulacionId" || error.PropertyName.StartsWith("TipoTrabajoTitulacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TipoTrabajoTitulacionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.TipoTrabajoTitulacionId = 1;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = null!;
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [];
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [0];
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [-1];
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "AreasConocimientoIds" || error.PropertyName.StartsWith("AreasConocimientoIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AreasConocimientoIdsDosElementos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.AreasConocimientoIds = [1, 2];
        var result = new PerfilUsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
