namespace AGPTUG.Business.Services.Herramientas.SimilitudPropuestas.Interfaces;

public interface ISimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararPropuestasNombre(string nombre, CancellationToken cancellationToken);
}
