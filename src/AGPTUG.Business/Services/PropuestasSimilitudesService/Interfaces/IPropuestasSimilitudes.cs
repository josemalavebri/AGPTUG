
namespace AGPTUG.Business.Services.Tesis.Interfaces;

public interface IPropuestasSimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararTesisNombre(
            string nombre,
            CancellationToken cancellationToken);
}