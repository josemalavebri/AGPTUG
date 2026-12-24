namespace AGPTUG.Web.Models.Api;

public class ApiResponse<T>
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Pagination? Pagination { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }


    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ErrorResponse? Error { get; set; }

    public static ApiResponse<T> Success(
        T? data = default,
        Pagination? pagination = default)
        => new()
        {
            Data = data,
            Pagination = pagination,
        };

    public static ApiResponse<T> Fail(
        ErrorCode code,
        string message,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
        => new()
        {
            Error = new ErrorResponse
            {
                Code = code,
                Message = message,
                ValidationErrors = validationErrors
            }
        };
}
