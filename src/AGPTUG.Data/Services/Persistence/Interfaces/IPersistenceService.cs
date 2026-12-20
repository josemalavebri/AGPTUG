namespace AGPTUG.Data.Services.Persistence.Interfaces;

public interface IPersistenceService
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> operation);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> operation,
        CancellationToken cancellationToken = default);
}
 