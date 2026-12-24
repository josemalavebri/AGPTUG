namespace AGPTUG.Web.Models.Api;

public class ErrorResponse
{
    public ErrorCode Code { get; set; }

    public string Message { get; set; } = null!;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; set; }
}
