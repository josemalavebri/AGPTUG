namespace AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

public interface IPropuestasSimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararTesisNombre(string nombre, CancellationToken cancellationToken);
}
