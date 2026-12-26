using AGPTUG.Business.Security;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Infrastructure.Authorization;

[AttributeUsage(AttributeTargets.Class)]
public sealed class PermisoModuloAttribute : TypeFilterAttribute
{
    public PermisoModuloAttribute(Modulo modulo)
        : base(typeof(PermisoModuloFilter))
    {
        Arguments = [modulo];
    }
}
