namespace AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

public interface ISimilitudesApiClient
{
    Task<List<SimilitudBatchRes>> ObtenerSimilitudes(SimilitudBatchReq request, CancellationToken token);
}
