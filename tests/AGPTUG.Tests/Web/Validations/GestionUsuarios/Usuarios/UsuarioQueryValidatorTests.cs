using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioQueryValidatorTests
{
    [Fact]
    public void Validate_ConsultaInicial_SinErrores()
    {
        var result = new UsuarioQueryValidator().Validate(new UsuarioQueryDto());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0, 10, null)]
    [InlineData(1, 0, null)]
    [InlineData(1, 101, null)]
    [InlineData(1, 10, 0)]
    public void Validate_ConsultaInvalida_ConErrores(int page, int pageSize, int? rolId)
    {
        var result = new UsuarioQueryValidator().Validate(new UsuarioQueryDto
        {
            Page = page, PageSize = pageSize, RolId = rolId
        });

        Assert.False(result.IsValid);
    }
}
