namespace AGPTUG.Business.Services.Herramientas.Interfaces;

public interface ISimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararPropuestasNombre(string nombre, CancellationToken cancellationToken);
}
