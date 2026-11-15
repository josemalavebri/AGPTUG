using AGPTUG.Shared.Enums;

namespace AGPTUG.Business.Authorization;

public static class RolePermissions
{
    public static bool HasPermission(
        Role rol,
        Permission permission)
    {
        return permission switch
        {
            Permission.VerDashboardTecnicos =>
                rol is Role.Tecnico
                    or Role.Supervisor
                    or Role.Administrador,

            Permission.EditarTicketPropio =>
                true,

            Permission.EditarTicketGlobal =>
                rol is Role.Tecnico
                    or Role.Supervisor
                    or Role.Administrador,

            Permission.EliminarTicketPropio =>
                true,

            Permission.AsignarTicket =>
                rol is Role.Administrador,

            Permission.AdministrarUsuarios =>
                rol is Role.Administrador,

            _ => false
        };
    }
}