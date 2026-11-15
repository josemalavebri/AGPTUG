namespace AGPTUG.Data.Common.Exceptions;

public class InvalidRelationException : PersistenceException
{
    public InvalidRelationException()
        : base(
            ErrorCode.BadRequest,
            PersistenceMessages.ERROR_RELACION_INVALIDA)
    {
    }
}