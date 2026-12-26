using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Security;
using AGPTUG.Models.RevisionAcademica.Asignaciones.Response;
using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Security;

namespace AGPTUG.Tests.Unit.Business.Security;

public sealed class AutorizadorOperacionesTests
{
    private readonly AutorizadorOperaciones _autorizador = new();

    [Theory]
    [InlineData(Role.Administrador, Modulo.Propuestas, Accion.Editar)]
    [InlineData(Role.Coordinador, Modulo.Asignaciones, Accion.Crear)]
    [InlineData(Role.Revisor, Modulo.Revisiones, Accion.AgregarObservacion)]
    [InlineData(Role.Revisor, Modulo.Revisiones, Accion.SolicitarCambioRevisor)]
    [InlineData(Role.Dev, Modulo.Usuarios, Accion.Eliminar)]
    public void Can_PermisoConcedido_DevuelveTrue(
        Role rol, Modulo modulo, Accion accion)
    {
        Assert.True(_autorizador.Can(Actor(1, rol), modulo, accion));
    }

    [Theory]
    [InlineData(Role.Revisor, Modulo.Propuestas, Accion.Editar)]
    [InlineData(Role.Coordinador, Modulo.Propuestas, Accion.Editar)]
    [InlineData(Role.Administrador, Modulo.Pilotos, Accion.Crear)]
    [InlineData(Role.Revisor, Modulo.Revisiones, Accion.Editar)]
    [InlineData(Role.Coordinador, Modulo.Roles, Accion.Consultar)]
    [InlineData(Role.Coordinador, Modulo.VersionesPropuestas, Accion.Consultar)]
    public void Require_PermisoDenegado_Devuelve403(
        Role rol, Modulo modulo, Accion accion)
    {
        var error = Assert.Throws<BusinessException>(
            () => _autorizador.Require(Actor(1, rol), modulo, accion));

        Assert.Equal(ErrorCode.Forbidden, error.Code);
    }

    [Fact]
    public void Can_CombinaPermisosDeVariosRoles()
    {
        var actor = Actor(1, Role.Coordinador, Role.Revisor);

        Assert.True(_autorizador.Can(actor, Modulo.Asignaciones, Accion.Crear));
        Assert.True(_autorizador.Can(actor, Modulo.Revisiones, Accion.Consultar));
    }

    [Fact]
    public void RequireAsignacion_RechazaAsignacionDeOtroRevisor()
    {
        var asignacion = new AsignacionDetailResponseDto { Id = 3, UsuarioId = 9 };

        var error = Assert.Throws<BusinessException>(() =>
            _autorizador.RequireAsignacion(
                Actor(1, Role.Revisor), asignacion, Accion.Consultar));

        Assert.Equal(ErrorCode.Forbidden, error.Code);
    }

    [Fact]
    public void RequireAsignacion_PermiteAsignacionPropia()
    {
        var asignacion = new AsignacionDetailResponseDto { Id = 3, UsuarioId = 1 };

        _autorizador.RequireAsignacion(
            Actor(1, Role.Revisor), asignacion, Accion.Consultar);
    }

    private static UsuarioActor Actor(int id, params Role[] roles) =>
        new(id, roles.ToHashSet());
}
