namespace AGPTUG.Business.Services.Interfaces;

public interface ITesisService
{
    Task CompararTesisNombre(string nombre, string connectionId, CancellationToken token);
}
