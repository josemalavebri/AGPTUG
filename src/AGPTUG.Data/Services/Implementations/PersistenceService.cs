
using AGPTUG.Data.Common.Const;

namespace AGPTUG.Data.Services.Implementations;

public class PersistenceService : IPersistenceService
{
    private readonly AGPTUGDbContext _context;
    private readonly ILogger<PersistenceService> _logger;

    public PersistenceService(
        AGPTUGDbContext context,
        ILogger<PersistenceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // READ
    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> operation)
    {
        try
        {
            return await operation();
        }
        catch (DbException ex)
        {
            throw LogAndTranslate(
                TranslateReadException(ex),
                "Error durante una operación de lectura.");
        }
    }

    // WRITE
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug(
                "Iniciando persistencia de cambios.");

            await _context.SaveChangesAsync(
                cancellationToken);

            _logger.LogDebug(
                "Cambios persistidos correctamente.");
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw LogAndTranslate(
                TranslateWriteException(ex),
                "Error de concurrencia al persistir cambios.");
        }
        catch (DbUpdateException ex)
        {
            throw LogAndTranslate(
                TranslateWriteException(ex),
                "Error al persistir cambios.");
        }
        catch (DbException ex)
        {
            throw LogAndTranslate(
                TranslateWriteException(ex),
                "Error de base de datos al persistir cambios.");
        }
    }

    // EXCEPTION TRANSLATION
    private static PersistenceException TranslateReadException(
        DbException ex)
    {
        return new PersistenceException(
            ErrorCode.PersistenceRead,
            PersistenceMessages.ERROR_CONSULTA,
            ex);
    }

    private static PersistenceException TranslateWriteException(
        DbUpdateConcurrencyException ex)
    {
        return new PersistenceException(
            ErrorCode.Conflict,
            PersistenceMessages.ERROR_CONCURRENCIA,
            ex);
    }

    private static PersistenceException TranslateWriteException(
        DbUpdateException ex)
    {
        return new PersistenceException(
            ErrorCode.PersistenceWrite,
            PersistenceMessages.ERROR_GUARDAR,
            ex);
    }

    private static PersistenceException TranslateWriteException(
        DbException ex)
    {
        return new PersistenceException(
            ErrorCode.PersistenceWrite,
            PersistenceMessages.ERROR_GUARDAR,
            ex);
    }

    // LOGGING
    private PersistenceException LogAndTranslate(
        PersistenceException exception,
        string message)
    {
        _logger.LogError(
            exception,
            message);

        return exception;
    }
}
