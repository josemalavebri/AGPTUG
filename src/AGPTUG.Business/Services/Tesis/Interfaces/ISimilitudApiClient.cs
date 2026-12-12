using AGPTUG.Models.Tesis.Request;
using AGPTUG.Models.Tesis.Response;

namespace AGPTUG.Business.Interfaces;

public interface ISimilitudApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken token);
}