namespace AGPTUG.Data.Common.Exceptions;

public class EntityNotFoundException : PersistenceException
{
    public EntityNotFoundException(string entity, int id)
        : base(
            ErrorCode.NotFound,
            $"{PersistenceMessages.ERROR_ENTIDAD_NO_ENCONTRADA} Entidad: {entity}. ID: {id}.")
    {
    }
}