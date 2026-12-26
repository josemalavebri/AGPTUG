using AGPTUG.Business.Security;
using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Web.Services.Security;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AGPTUG.Web.Infrastructure.Authorization;

public sealed class PermisoModuloFilter(
    Modulo modulo,
    IAutorizadorOperaciones autorizador,
    IAuthenticatedUser usuario) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var accion = ObtenerAccion(context);
        autorizador.Require(usuario.Usuario, modulo, accion);
        await next();
    }

    private static Accion ObtenerAccion(ActionExecutingContext context)
    {
        if (context.ActionDescriptor is ControllerActionDescriptor descriptor)
        {
            var permiso = descriptor.MethodInfo
                .GetCustomAttributes(typeof(PermisoAccionAttribute), true)
                .Cast<PermisoAccionAttribute>()
                .FirstOrDefault();

            if (permiso is not null)
                return permiso.Accion;
        }

        return context.HttpContext.Request.Method switch
        {
            "GET" => Accion.Consultar,
            "POST" => Accion.Crear,
            "PUT" or "PATCH" => Accion.Editar,
            "DELETE" => Accion.Eliminar,
            _ => throw new BusinessException(
                ErrorCode.Forbidden,
                "No tiene permiso para realizar esta operación.")
        };
    }
}
