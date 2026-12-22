
namespace AGPTUG.Infrastructure.Similitud;

public interface ISimilitudesApiClient
{
    Task<List<SimilitudBatch>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken cancellationToken);
}