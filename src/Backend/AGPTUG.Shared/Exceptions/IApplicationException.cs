using AGPTUG.Shared.Enums;

namespace AGPTUG.Shared.Exceptions;

public interface IApplicationException
{
    ErrorCode Code { get; }

    string Message { get; }


}