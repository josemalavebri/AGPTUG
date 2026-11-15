using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using AGPTUG.Shared.Enums;
using AGPTUG.Web.Mappers;

namespace AGPTUG.Web.Infra.Authorization;

public sealed class ApiAuthorizationMiddlewareResultHandler
    : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler;

    public ApiAuthorizationMiddlewareResultHandler()
    {
        _defaultHandler =
            new AuthorizationMiddlewareResultHandler();
    }

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            if (authorizeResult.Challenged)
            {
                await ApiResponseWriterMapper.WriteErrorResponseAsync(
                    context,
                    StatusCodes.Status401Unauthorized,
                    ErrorCode.Unauthorized,
                    "No está autenticado o la sesión no es válida.");
                return;
            }

            if (authorizeResult.Forbidden)
            {
                await ApiResponseWriterMapper.WriteErrorResponseAsync(
                    context,
                    StatusCodes.Status403Forbidden,
                    ErrorCode.Forbidden,
                    "No tiene permisos para acceder a este recurso.");
                return;
            }
        }

        await _defaultHandler.HandleAsync(
            next,
            context,
            policy,
            authorizeResult);
    }
}