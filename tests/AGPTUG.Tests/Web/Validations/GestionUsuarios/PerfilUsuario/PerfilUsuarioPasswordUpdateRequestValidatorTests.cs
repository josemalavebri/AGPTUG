using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.PerfilUsuario;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionUsuarios.PerfilUsuario;

public sealed class PerfilUsuarioPasswordUpdateRequestValidatorTests
{
    private static PerfilUsuarioPasswordUpdateRequestDto CrearSolicitudValida() => new()
    {
        ContrasenaActual = "Anterior123",
        NuevaContrasena = "Clave123",
        ConfirmarContrasena = "Clave123",
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ContrasenaActualVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ContrasenaActual = "";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ContrasenaActual" || error.PropertyName.StartsWith("ContrasenaActual[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ContrasenaActualNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ContrasenaActual = null!;
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ContrasenaActual" || error.PropertyName.StartsWith("ContrasenaActual[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = null!;
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaCorta_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "Abc1234";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaSinMayuscula_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "clave123";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaSinMinuscula_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "CLAVE123";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaSinNumero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "ClaveSegura";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NuevaContrasena" || error.PropertyName.StartsWith("NuevaContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NuevaContrasenaMinimoValido_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NuevaContrasena = "Clave123";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ConfirmarContrasenaDistinta_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ConfirmarContrasena = "OtraClave123";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ConfirmarContrasena" || error.PropertyName.StartsWith("ConfirmarContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ConfirmarContrasenaVacia_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ConfirmarContrasena = "";
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ConfirmarContrasena" || error.PropertyName.StartsWith("ConfirmarContrasena[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ConfirmarContrasenaNula_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ConfirmarContrasena = null!;
        var result = new PerfilUsuarioPasswordUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ConfirmarContrasena" || error.PropertyName.StartsWith("ConfirmarContrasena[", StringComparison.Ordinal));
    }
}
