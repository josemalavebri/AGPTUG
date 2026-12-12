namespace AGPTUG.Data.Services.Persistence.Implementations;

public class PersistenceService : IPersistenceService
{
    private readonly AGPTUGDbContext _context;
    private readonly ILogger<PersistenceService> _logger;

    public PersistenceService(AGPTUGDbContext context, ILogger<PersistenceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // READ
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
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


    // TRANSACTION
    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            _logger.LogDebug(
                "Iniciando transacción de persistencia.");

            var result = await operation();

            await transaction.CommitAsync(cancellationToken);

            _logger.LogDebug(
                "Transacción confirmada correctamente.");

            return result;
        }
        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync(cancellationToken);

                _logger.LogWarning(
                    "Transacción revertida por un error.");
            }
            catch (Exception rollbackException)
            {
                _logger.LogError(
                    rollbackException,
                    "Error al revertir la transacción.");
            }

            switch (ex)
            {
                case DbUpdateConcurrencyException concurrencyException:
                    throw LogAndTranslate(
                        TranslateWriteException(concurrencyException),
                        "Error de concurrencia durante la transacción.");

                case DbUpdateException updateException:
                    throw LogAndTranslate(
                        TranslateWriteException(updateException),
                        "Error al persistir cambios durante la transacción.");

                case DbException databaseException:
                    throw LogAndTranslate(
                        TranslateWriteException(databaseException),
                        "Error de base de datos durante la transacción.");

                default:
                    _logger.LogError(
                        ex,
                        "Error durante la ejecución de la transacción.");

                    throw;
            }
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
            ErrorCode.PersistenceWrite,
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
