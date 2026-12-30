using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Validations.GestionUsuarios;
using AGPTUG.Shared.Enums;

namespace AGPTUG.Tests.Unit.Business.Validations;

public sealed class UsuariosBusinessValidatorTests
{
    [Fact]
    public void ValidateCreate_ConPerfilDocenteIncompleto_DevuelveErroresDeCampo()
    {
        var error = Assert.Throws<BusinessException>(() =>
            new UsuariosBusinessValidator().ValidateCreate(new()
            {
                PerfilDocente = new()
            }));

        Assert.Equal(ErrorCode.Validation, error.Code);
        Assert.Contains("perfilDocente.tituloTercerNivel", error.ValidationErrors!.Keys);
        Assert.Contains("perfilDocente.areasConocimientoIds", error.ValidationErrors.Keys);
    }

    [Fact]
    public void ValidateCreateUniqueness_CuandoHayDuplicados_IndicaCadaCampo()
    {
        var validator = new UsuariosBusinessValidator();

        var error = Assert.Throws<BusinessException>(() =>
            validator.ValidateCreateUniqueness(true, false, true, true));

        Assert.Equal(ErrorCode.Validation, error.Code);
        Assert.NotNull(error.ValidationErrors);
        Assert.Contains("cedula", error.ValidationErrors.Keys);
        Assert.Contains("correoPersonal", error.ValidationErrors.Keys);
        Assert.Contains("correoInstitucional", error.ValidationErrors.Keys);
    }

    [Fact]
    public void ValidateCreateUniqueness_CuandoNoHayDuplicados_PermiteCrear()
    {
        new UsuariosBusinessValidator().ValidateCreateUniqueness(false, false, false, false);
    }
}
