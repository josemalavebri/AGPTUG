namespace AGPTUG.Web.Infrastructure.Middleware;

public sealed class ExceptionMiddleware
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
            _exceptionLoggingService.Log(context, ex);

            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                throw;
            }

            await HandleApiExceptionAsync(context, ex);
        }
    }

    private static async Task HandleApiExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        if (context.Response.HasStarted)
        {
            throw exception;
        }

        if (exception is IApplicationException applicationException)
        {
            int statusCode = MapStatusCode(applicationException.Code);

            await ApiResponseWriterMapper.WriteErrorResponseAsync(
                context,
                statusCode,
                applicationException.Code,
                applicationException.Message,
                (exception as ValidationWebException)?.ValidationErrors
                    ?? (exception as BusinessException)?.ValidationErrors);

            return;
        }

        await ApiResponseWriterMapper.WriteErrorResponseAsync(
            context,
            StatusCodes.Status500InternalServerError,
            ErrorCode.InternalError,
            "Ocurrió un error inesperado - Exception.");
    }

    private static int MapStatusCode(ErrorCode code)
    {
        return code switch
        {
            ErrorCode.Validation => StatusCodes.Status400BadRequest,
            ErrorCode.BadRequest => StatusCodes.Status400BadRequest,
            ErrorCode.InvalidOperation => StatusCodes.Status400BadRequest,

            ErrorCode.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCode.InvalidCredentials => StatusCodes.Status401Unauthorized,
            ErrorCode.AccountNotFound => StatusCodes.Status401Unauthorized,

            ErrorCode.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCode.UnauthorizedAction => StatusCodes.Status403Forbidden,

            ErrorCode.NotFound => StatusCodes.Status404NotFound,

            ErrorCode.Conflict => StatusCodes.Status409Conflict,
            ErrorCode.Concurrency => StatusCodes.Status409Conflict,

            ErrorCode.BusinessRule => StatusCodes.Status422UnprocessableEntity,

            ErrorCode.PersistenceRead => StatusCodes.Status500InternalServerError,
            ErrorCode.PersistenceWrite => StatusCodes.Status500InternalServerError,
            ErrorCode.InternalError => StatusCodes.Status500InternalServerError,

            ErrorCode.Infrastructure => StatusCodes.Status503ServiceUnavailable,

            _ => StatusCodes.Status500InternalServerError
        };
    }
}
