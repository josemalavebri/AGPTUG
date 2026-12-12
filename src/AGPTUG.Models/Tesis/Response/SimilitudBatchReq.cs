using System.Text.Json.Serialization;

namespace AGPTUG.Models.Tesis.Request;

public class SimilitudBatchReq
{
    [JsonPropertyName("textoBase")]
    public string TextoBase { get; set; } = string.Empty;

    [JsonPropertyName("textos")]
    public List<string> Textos { get; set; } = [];
}