namespace AGPTUG.Data.Common.Const;

public static class PersistenceMessages
{
    // OPERACIONES

    public const string ERROR_CONSULTA =
        "No fue posible consultar la información.";

    public const string ERROR_GUARDAR =
        "No fue posible guardar la información.";

    public const string ERROR_ACTUALIZAR =
        "No fue posible actualizar la información.";

    public const string ERROR_ELIMINAR =
        "No fue posible eliminar la información.";

    // CONCURRENCIA

    public const string ERROR_CONCURRENCIA =
        "No fue posible completar la operación debido a un conflicto de concurrencia.";

    // ENTIDADES

    public const string ERROR_ENTIDAD_NO_ENCONTRADA =
        "No se encontró el registro solicitado.";

    // RELACIONES

    public const string ERROR_RELACION_INVALIDA =
        "Una o más relaciones proporcionadas no son válidas.";
}