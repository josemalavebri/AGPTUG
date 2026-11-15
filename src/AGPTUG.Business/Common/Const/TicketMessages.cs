namespace AGPTUG.Business.Common.Const;

public static class TicketMessages
{
    public const string NOT_FOUND =
        "El ticket no existe.";

    public const string ATTACHMENT_NOT_FOUND =
        "No se encuentra el adjunto del ticket.";

    public const string UPDATE_ONLY_WHEN_OPEN =
        "El ticket no puede ser actualizado porque no se encuentra en estado Abierto.";

    public const string UPDATE_NOT_ALLOWED =
        "No tiene permisos para actualizar este ticket.";

    public const string DELETE_ONLY_WHEN_OPEN =
        "El ticket no puede ser eliminado porque no se encuentra en estado Abierto.";

    public const string DELETE_NOT_ALLOWED =
        "No tiene permisos para eliminar este ticket.";
    public const string TICKET_MUST_BE_OPEN =
        "El ticket debe estar en estado Abierto.";
}