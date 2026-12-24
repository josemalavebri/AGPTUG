using AGPTUG.Business.Common.Mappings;

namespace AGPTUG.Business.Services.Herramientas.Implementations;

public class SimilitudesService : ISimilitudesService
{
    private readonly IPropuestasHistoricasRepository _repository;
    private readonly ISimilitudesApiClient _similitudApi;

    private const int PAGE_SIZE = 1000;
    private const int TOP_SIZE = 100;

    public SimilitudesService(
        IPropuestasHistoricasRepository repository,
        ISimilitudesApiClient similitudApi)
    {
        _repository = repository;
        _similitudApi = similitudApi;
    }

    public async IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudResponseDto>>
        CompararPropuestasNombre(
            string nombre,
            [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var top100 = new List<PropuestaSimilitudResponseDto>();
        var page = 1;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var resultado = await _repository.GetAllAsync(
                page,
                PAGE_SIZE,
                null);

            if (resultado.Items.Count == 0)
                yield break;

            var propuestas = PropuestasSimilitudesMapper.ToDto(resultado.Items);

            var request = new SimilitudBatchReq
            {
                TextoBase = nombre,
                Textos = propuestas
                    .Select(t => t.Nombre)
                    .ToList()
            };

            var similitudes = await _similitudApi.ObtenerSimilitudes(
                request,
                cancellationToken);

            SimilarityMapper.AsignarSimilitudes(
                propuestas,
                similitudes);

            top100 = ActualizarTop100(top100, propuestas);

            yield return top100.ToList();

            if (page >= resultado.TotalPages)
                yield break;

            page++;
        }
    }

    private static List<PropuestaSimilitudResponseDto> ActualizarTop100(
        List<PropuestaSimilitudResponseDto> top100,
        List<PropuestaSimilitudResponseDto> nuevasPropuestas)
    {
        return top100
            .Concat(nuevasPropuestas)
            .Where(t => !string.IsNullOrWhiteSpace(
                t.PorcentajeSimilitud))
            .OrderByDescending(t => ObtenerPorcentaje(
                t.PorcentajeSimilitud))
            .Take(TOP_SIZE)
            .ToList();
    }

    private static double ObtenerPorcentaje(string porcentaje)
    {
        return double.TryParse(
            porcentaje.Replace("%", "").Trim(),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var resultado)
                ? resultado
                : 0;
    }
}
