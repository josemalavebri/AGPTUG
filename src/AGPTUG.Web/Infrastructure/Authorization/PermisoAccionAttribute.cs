using AGPTUG.Business.Security;

namespace AGPTUG.Web.Infrastructure.Authorization;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PermisoAccionAttribute(Accion accion) : Attribute
{
    public Accion Accion { get; } = accion;
}
