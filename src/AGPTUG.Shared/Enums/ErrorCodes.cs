namespace AGPTUG.Shared.Enums;

public enum ErrorCode
{
    Validation,
    BusinessRule,
    NotFound,
    Conflict,
    Forbidden,
    Unauthorized,
    UnauthorizedAction,
    Infrastructure,
    PersistenceRead,
    PersistenceWrite,
    Concurrency,
    InternalError,
    InvalidCredentials,
    InvalidOperation,
    InvalidToken,
}