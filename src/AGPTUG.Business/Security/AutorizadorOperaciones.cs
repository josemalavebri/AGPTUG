namespace AGPTUG.Business.Security;

public sealed class AutorizadorOperaciones : IAutorizadorOperaciones
{
    private static readonly IReadOnlyDictionary<
        Role, IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>>> Permisos =
        CrearPermisos();

    public bool Can(UsuarioActor actor, Modulo modulo, Accion accion)
    {
        return actor.Roles.Any(rol => TienePermiso(rol, modulo, accion));
    }

    public void Require(UsuarioActor actor, Modulo modulo, Accion accion)
    {
        if (!Can(actor, modulo, accion))
            throw new BusinessException(
                ErrorCode.Forbidden,
                "No tiene permiso para realizar esta operación.");
    }

    public void RequireAsignacion(
        UsuarioActor actor,
        AsignacionDetailResponseDto asignacion,
        Accion accion)
    {
        Require(actor, Modulo.Revisiones, accion);

        if (!actor.Roles.Contains(Role.Dev) && asignacion.UsuarioId != actor.Id)
            throw new BusinessException(
                ErrorCode.Forbidden,
                "No tiene permiso para esta asignación.");
    }

    private static bool TienePermiso(Role rol, Modulo modulo, Accion accion)
    {
        return Permisos.TryGetValue(rol, out var modulos)
            && modulos.TryGetValue(modulo, out var acciones)
            && acciones.Contains(accion);
    }

    private static IReadOnlyDictionary<
        Role, IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>>> CrearPermisos()
    {
        return new Dictionary<Role, IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>>>
        {
            [Role.Administrador] = PermisosAdministrador(),
            [Role.Coordinador] = PermisosCoordinador(),
            [Role.Revisor] = PermisosRevisor(),
            [Role.Dev] = PermisosDesarrollador()
        };
    }

    private static IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>> PermisosAdministrador()
    {
        var permisos = PermisosComunes();
        foreach (var modulo in new[]
        {
            Modulo.Usuarios, Modulo.Roles, Modulo.PerfilesDocentes,
            Modulo.CiclosAcademicos, Modulo.Estudiantes,
            Modulo.Propuestas, Modulo.VersionesPropuestas, Modulo.AreasConocimiento,
            Modulo.LineasInvestigacion, Modulo.TiposTrabajosTitulacion
        })
            permisos[modulo] = Acciones(Accion.Consultar, Accion.Crear,
                Accion.Editar, Accion.Eliminar);

        permisos[Modulo.Pilotos] = Acciones(Accion.Consultar);
        return permisos;
    }

    private static IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>> PermisosCoordinador()
    {
        var permisos = PermisosComunes();
        foreach (var modulo in new[]
        {
            Modulo.Usuarios, Modulo.PerfilesDocentes,
            Modulo.CiclosAcademicos, Modulo.Propuestas,
            Modulo.Dashboard, Modulo.Revisores, Modulo.Seguimiento
        })
            permisos[modulo] = Acciones(Accion.Consultar);

        permisos[Modulo.Pilotos] = Acciones(
            Accion.Consultar, Accion.Crear, Accion.Editar);
        permisos[Modulo.Asignaciones] = Acciones(
            Accion.Consultar, Accion.Crear);
        return permisos;
    }

    private static IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>> PermisosRevisor()
    {
        var permisos = PermisosComunes();
        permisos[Modulo.LineasInvestigacion] = Acciones(Accion.Consultar);
        permisos[Modulo.Revisiones] = Acciones(
            Accion.Consultar, Accion.Crear,
            Accion.AgregarObservacion, Accion.SolicitarCambioRevisor);
        return permisos;
    }

    private static IReadOnlyDictionary<Modulo, IReadOnlySet<Accion>> PermisosDesarrollador()
    {
        return Enum.GetValues<Modulo>().ToDictionary(
            modulo => modulo,
            _ => (IReadOnlySet<Accion>)Acciones(Enum.GetValues<Accion>()));
    }

    private static Dictionary<Modulo, IReadOnlySet<Accion>> PermisosComunes()
    {
        return new Dictionary<Modulo, IReadOnlySet<Accion>>
        {
            [Modulo.PerfilPropio] = Acciones(
                Accion.Consultar, Accion.Editar, Accion.CambiarContrasena),
            [Modulo.Herramientas] = Acciones(Accion.Consultar)
        };
    }

    private static IReadOnlySet<Accion> Acciones(params Accion[] acciones)
    {
        return new HashSet<Accion>(acciones);
    }
}
