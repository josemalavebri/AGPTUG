using AGPTUG.Models.Tesis.Similitud.Request;
using AGPTUG.Models.Tesis.Similitud.Response;

namespace AGPTUG.Business.Services.Tesis.Interfaces;

public interface ISimilitudApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken token);
}