
namespace AGPTUG.Infrastructure.Similitud;

public interface ISimilitudesApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken cancellationToken);
}