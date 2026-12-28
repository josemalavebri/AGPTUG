using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioUpdateRequestValidatorTests
{
    private static UsuarioUpdateRequestDto CrearSolicitudValida() => new()
    {
        Nombres = "Texto válido",
        Apellidos = "Texto válido",
        CorreoPersonal = "persona@example.test",
        Telefono = "0912345678",
        CarreraId = 1,
        RolesIds = [1],
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new UsuarioUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = null!;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "   ";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = new string('a', 100);
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = new string('a', 101);
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresConNumeros_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "Ana123";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresConSimbolos_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "Ana@";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Nombres" || error.PropertyName.StartsWith("Nombres[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombresAcentos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "María José";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombresApostrofe_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Nombres = "D'Angelo";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = null!;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "   ";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = new string('a', 100);
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = new string('a', 101);
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosConNumeros_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "Ana123";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosConSimbolos_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "Ana@";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Apellidos" || error.PropertyName.StartsWith("Apellidos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApellidosAcentos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "María José";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ApellidosApostrofe_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Apellidos = "D'Angelo";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CorreoNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = null!;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "   ";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorreoSinArroba_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = "correo-invalido";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("persona@example.test\n")]
    [InlineData("persona\r@example.test")]
    public void Validate_CorreoConSaltoDeLinea_ErrorDeCampo(string correo)
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = correo;

        var result = new UsuarioUpdateRequestValidator().Validate(request);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.CorreoPersonal));
    }

    [Fact]
    public void Validate_CorreoLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = new string('a', 137) + "@example.test";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CorreoExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CorreoPersonal = new string('a', 138) + "@example.test";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CorreoPersonal" || error.PropertyName.StartsWith("CorreoPersonal[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = null!;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "   ";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoCorto_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "123456789";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoLargo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "12345678901";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoLetras_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "123456789a";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Telefono" || error.PropertyName.StartsWith("Telefono[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TelefonoDiezDigitos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Telefono = "0912345678";
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_CarreraIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CarreraId = 0;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CarreraId" || error.PropertyName.StartsWith("CarreraId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CarreraIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.CarreraId = -1;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "CarreraId" || error.PropertyName.StartsWith("CarreraId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CarreraIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.CarreraId = 1;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_RolesIdsNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = null!;
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RolesIds" || error.PropertyName.StartsWith("RolesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RolesIdsVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = [];
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RolesIds" || error.PropertyName.StartsWith("RolesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RolesIdsIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = [0];
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RolesIds" || error.PropertyName.StartsWith("RolesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RolesIdsIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = [-1];
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RolesIds" || error.PropertyName.StartsWith("RolesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RolesIdsDosElementos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = [1, 2];
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_RolesIdsDuplicados_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.RolesIds = [1, 1];
        var result = new UsuarioUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "RolesIds" || error.PropertyName.StartsWith("RolesIds[", StringComparison.Ordinal));
    }
}
