namespace AGPTUG.Web.Common.Mapping;

public static class ApiResponseWriterMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task WriteErrorResponseAsync(
        HttpContext context,
        int statusCode,
        ErrorCode code,
        string message,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.Fail(code, message, validationErrors);


        var json = JsonSerializer.Serialize(response, JsonOptions);

        await context.Response.WriteAsync(json);
    }
}
