using System.Text.Json.Serialization;
using AGPTUG.Shared.Enums;
using AGPTUG.Api.Models.Api;

namespace AGPTUG.Api.Models.Api;

public class ApiResponse<T>
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Pagination? Pagination { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Token { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ErrorResponse? Error { get; set; }

    public static ApiResponse<T> Success(
        T? data = default,
        Pagination? pagination = default,
        string? token = default)
        => new()
        {
            Data = data,
            Pagination = pagination,
            Token = token
        };

    public static ApiResponse<T> Fail(
        ErrorCode code,
        string message)
        => new()
        {
            Error = new ErrorResponse
            {
                Code = code,
                Message = message
            }
        };
}