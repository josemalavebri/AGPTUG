using AGPTUG.Models.Auth;
using AGPTUG.Web.Infrastructure.Validations.Auth;

namespace AGPTUG.Tests.Unit.Web.Validations.Auth;

public sealed class AuthLoginRequestValidatorTests
{
    private static AuthLoginRequestDto CrearSolicitudValida() => new()
    {
        Identificador = "Texto válido",
        Password = "Texto válido",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new AuthLoginRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_IdentificadorNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Identificador = null!;
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Identificador" || error.PropertyName.StartsWith("Identificador[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_IdentificadorVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Identificador = "";
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Identificador" || error.PropertyName.StartsWith("Identificador[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_IdentificadorEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Identificador = "   ";
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Identificador" || error.PropertyName.StartsWith("Identificador[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_IdentificadorLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Identificador = new string('a', 150);
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_IdentificadorExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Identificador = new string('a', 151);
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Identificador" || error.PropertyName.StartsWith("Identificador[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PasswordNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Password = null!;
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Password" || error.PropertyName.StartsWith("Password[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PasswordVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Password = "";
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Password" || error.PropertyName.StartsWith("Password[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PasswordEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Password = "   ";
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Password" || error.PropertyName.StartsWith("Password[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PasswordLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Password = new string('a', 100);
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_PasswordExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Password = new string('a', 101);
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Password" || error.PropertyName.StartsWith("Password[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_IdentificadorCedula_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Identificador = "0912345678";
        var result = new AuthLoginRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}
