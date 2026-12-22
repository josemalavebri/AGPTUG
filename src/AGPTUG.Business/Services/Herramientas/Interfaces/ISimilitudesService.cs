namespace AGPTUG.Business.Services.Herramientas.Interfaces;

public interface ISimilitudesService
{
    IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudResponseDto>>
        CompararPropuestasNombre(string nombre, CancellationToken cancellationToken);
}
