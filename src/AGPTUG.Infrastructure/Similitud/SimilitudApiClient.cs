using System.Net.Http.Json;
using AGPTUG.Infrastructure.Similitud;
using AGPTUG.Models.Tesis.Similitud.Request;
using AGPTUG.Models.Tesis.Similitud.Response;

namespace AGPTUG.Infrastructure.Similitud;

public class SimilitudApiClient : ISimilitudApiClient
{
    private readonly HttpClient _httpClient;

    public SimilitudApiClient(HttpClient httpClient)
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