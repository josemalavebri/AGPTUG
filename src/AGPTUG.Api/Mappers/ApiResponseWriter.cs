using AGPTUG.Api.Models.Api;
using AGPTUG.Shared.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AGPTUG.Api.Mappers;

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
        string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.Fail(code, message);

        var json = JsonSerializer.Serialize(response, JsonOptions);

        await context.Response.WriteAsync(json);
    }


}