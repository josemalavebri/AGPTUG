namespace AGPTUG.Web.Services.Log;

public class ExceptionLoggingService
{
    private readonly ILogger<ExceptionLoggingService> _logger;

    public ExceptionLoggingService(
        ILogger<ExceptionLoggingService> logger)
    {
        _logger = logger;
    }

    public void Log(
        HttpContext context,
        Exception exception)
    {
        if (exception is IApplicationException applicationException)
        {
            LogApplicationException(
                context,
                exception,
                applicationException);

            return;
        }

        _logger.LogError(
            exception,
            "Excepción no controlada durante la solicitud HTTP. " +
            "Method: {Method}, Path: {Path}, TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            context.TraceIdentifier);
    }

    private void LogApplicationException(
        HttpContext context,
        Exception exception,
        IApplicationException applicationException)
    {
        var level = GetLogLevel(
            applicationException.Code);

        _logger.Log(
            level,
            exception,
            "Error durante la solicitud HTTP. " +
            "Method: {Method}, Path: {Path}, " +
            "ErrorCode: {ErrorCode}, TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            applicationException.Code,
            context.TraceIdentifier);
    }

    private static LogLevel GetLogLevel(
        ErrorCode code)
    {
        return code switch
        {
            ErrorCode.NotFound =>
                LogLevel.Information,

            ErrorCode.Validation =>
                LogLevel.Warning,

            ErrorCode.BusinessRule =>
                LogLevel.Warning,

            ErrorCode.Conflict =>
                LogLevel.Warning,

            ErrorCode.Unauthorized =>
                LogLevel.Warning,

            ErrorCode.InvalidCredentials =>
                LogLevel.Information,

            ErrorCode.AccountNotFound =>
                LogLevel.Information,

            ErrorCode.Forbidden =>
                LogLevel.Warning,

            ErrorCode.PersistenceRead =>
                LogLevel.Error,

            ErrorCode.PersistenceWrite =>
                LogLevel.Error,

            ErrorCode.Infrastructure =>
                LogLevel.Error,

            ErrorCode.InternalError =>
                LogLevel.Error,

            _ =>
                LogLevel.Error
        };
    }
}
