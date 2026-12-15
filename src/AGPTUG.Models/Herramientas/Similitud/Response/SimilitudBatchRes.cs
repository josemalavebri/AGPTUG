using System.Text.Json.Serialization;

namespace AGPTUG.Models.PropuestasSimilitud.Response;

public class SimilitudBatchRes
{
    [JsonPropertyName("indice")]
    public int Indice { get; set; }

    [JsonPropertyName("similitud")]
    public double Similitud { get; set; }

    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = string.Empty;
}