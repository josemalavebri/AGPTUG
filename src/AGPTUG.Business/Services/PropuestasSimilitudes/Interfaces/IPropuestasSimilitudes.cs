namespace AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

public interface IPropuestasSimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararPropuestasNombre(string nombre, CancellationToken cancellationToken);
}
