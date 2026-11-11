using AGPTUG.Shared.Enums;

namespace AGPTUG.Api.Models.Api;

public class ErrorResponse
{
    public ErrorCode Code { get; set; }

    public string Message { get; set; } = null!;
}