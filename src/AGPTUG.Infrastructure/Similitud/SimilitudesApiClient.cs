
namespace AGPTUG.Infrastructure.Similitud;

public class SimilitudesApiClient : ISimilitudesApiClient
{
    private readonly HttpClient _httpClient;

    public SimilitudesApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SimilitudBatchRes>> ObtenerSimilitudes(
        SimilitudBatchReq request,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "similitudes",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(
               cancellationToken);

        Console.WriteLine("=== RESPUESTA FASTAPI ===");
        Console.WriteLine(json);

        var resultados = await response.Content
            .ReadFromJsonAsync<List<SimilitudBatchRes>>(
                cancellationToken: cancellationToken);

        return resultados
            ?? throw new InvalidOperationException(
                "La API de similitud devolvió una respuesta nula.");
    }
}