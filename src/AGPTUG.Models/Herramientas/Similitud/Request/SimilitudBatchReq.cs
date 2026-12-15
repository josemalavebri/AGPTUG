using System.Text.Json.Serialization;

namespace AGPTUG.Models.Herramientas.Similitud.Request;

public class SimilitudBatchReq
{
    [JsonPropertyName("textoBase")]
    public string TextoBase { get; set; } = string.Empty;

    [JsonPropertyName("textos")]
    public List<string> Textos { get; set; } = [];
}