namespace AGPTUG.Shared.Enums;

public enum ErrorCode
{
    Validation,          // 400 - Solicitud incorrecta
    BadRequest,          // 400 - Solicitud incorrecta
    InvalidOperation,    // 400 - Solicitud incorrecta
    Unauthorized,        // 401 - No autorizado
    InvalidCredentials,  // 401 - No autorizado
    AccountNotFound,      // 401 - Cuenta no disponible para iniciar sesión
    Forbidden,           // 403 - Prohibido
    UnauthorizedAction,  // 403 - Prohibido
    NotFound,            // 404 - No encontrado
    Conflict,            // 409 - Conflicto
    Concurrency,         // 409 - Conflicto
    BusinessRule,        // 422 - Entidad no procesable
    PersistenceRead,     // 500 - Error interno del servidor
    PersistenceWrite,    // 500 - Error interno del servidor
    InternalError,       // 500 - Error interno del servidor
    Infrastructure,      // 503 - Servicio no disponible
}
