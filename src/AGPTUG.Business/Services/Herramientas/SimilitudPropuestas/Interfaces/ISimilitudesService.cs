namespace AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

public interface ISimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararPropuestasNombre(string nombre, CancellationToken cancellationToken);
}
