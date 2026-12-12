using AGPTUG.Models.Tesis.Request;
using AGPTUG.Models.Tesis.Response;

namespace AGPTUG.Infrastructure.Clients.Interfaces;

public interface ISimilitudApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken cancellationToken);
}