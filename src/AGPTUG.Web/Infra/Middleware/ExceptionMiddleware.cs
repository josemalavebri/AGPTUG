using Microsoft.AspNetCore.Http;
using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Exceptions;
using AGPTUG.Web.Mappers;
using AGPTUG.Web.Models.Api;
using AGPTUG.Web.Services;

namespace AGPTUG.Web.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ExceptionLoggingService _exceptionLoggingService;

    public ExceptionMiddleware(
        RequestDelegate next,
        ExceptionLoggingService exceptionLoggingService)
    {
        _next = next;
        _exceptionLoggingService = exceptionLoggingService;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _exceptionLoggingService.Log(
                context,
                ex);

            await HandleExceptionAsync(
                context,
                ex);
        }
    }

    private static async Task HandleExceptionAsync(
       HttpContext context,
       Exception exception)
    {
        if (exception is IApplicationException applicationException)
        {
            int statusCode = MapStatusCode(applicationException.Code);

            await ApiResponseWriterMapper.WriteErrorResponseAsync(
                context,
                statusCode,
                applicationException.Code,
                applicationException.Message);

            return;
        }

        await ApiResponseWriterMapper.WriteErrorResponseAsync(
            context,
            StatusCodes.Status500InternalServerError,
            ErrorCode.InternalError,
            "Ocurrió un error inesperado.");
    }

    private static int MapStatusCode(
        ErrorCode code)
    {
        return code switch
        {
            ErrorCode.Validation => StatusCodes.Status400BadRequest,
            ErrorCode.BusinessRule => StatusCodes.Status400BadRequest,
            ErrorCode.InvalidOperation => StatusCodes.Status400BadRequest,

            ErrorCode.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCode.InvalidCredentials => StatusCodes.Status401Unauthorized,
            ErrorCode.InvalidToken => StatusCodes.Status401Unauthorized,

            ErrorCode.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCode.UnauthorizedAction => StatusCodes.Status403Forbidden,

            ErrorCode.NotFound => StatusCodes.Status404NotFound,

            ErrorCode.Conflict => StatusCodes.Status409Conflict,
            ErrorCode.Concurrency => StatusCodes.Status409Conflict,

            ErrorCode.Infrastructure => StatusCodes.Status500InternalServerError,
            ErrorCode.PersistenceRead => StatusCodes.Status500InternalServerError,
            ErrorCode.PersistenceWrite => StatusCodes.Status500InternalServerError,
            ErrorCode.InternalError => StatusCodes.Status500InternalServerError,

            _ => StatusCodes.Status500InternalServerError
        };
    }
}