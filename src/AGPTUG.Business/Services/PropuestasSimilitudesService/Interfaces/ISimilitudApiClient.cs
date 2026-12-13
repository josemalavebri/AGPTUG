
namespace AGPTUG.Business.Services.Tesis.Interfaces;

public interface ISimilitudApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken token);
}