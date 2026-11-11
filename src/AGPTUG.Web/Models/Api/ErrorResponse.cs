using AGPTUG.Shared.Enums;

namespace AGPTUG.Web.Models.Api;

public class ErrorResponse
{
    public ErrorCode Code { get; set; }

    public string Message { get; set; } = null!;
}