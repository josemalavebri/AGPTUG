using AGPTUG.Models.Tesis.Similitud.Request;
using AGPTUG.Models.Tesis.Similitud.Response;

namespace AGPTUG.Infrastructure.Similitud;

public interface ISimilitudApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken cancellationToken);
}