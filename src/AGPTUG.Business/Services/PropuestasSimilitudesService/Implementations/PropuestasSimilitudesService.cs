using System.Globalization;
using System.Runtime.CompilerServices;
using AGPTUG.Business.Mapper;
using AGPTUG.Business.Services.Tesis.Interfaces;
using AGPTUG.Models.Tesis.Similitud.Request;
using AGPTUG.Models.Tesis.Similitud.Response;
using ISimilitudApiClient = AGPTUG.Infrastructure.Similitud.ISimilitudApiClient;

namespace AGPTUG.Business.Services.Tesis.Implementations;

public class PropuestasSimilitudesService : IPropuestasSimilitudesService
{
    private readonly IPropuestasHistoricasRepository _repository;
    private readonly ISimilitudApiClient _similitudApi;

    private const int PAGE_SIZE = 1000;
    private const int TOP_SIZE = 100;

    public PropuestasSimilitudesService(
        IPropuestasHistoricasRepository repository,
        ISimilitudApiClient similitudApi)
    {
        _repository = repository;
        _similitudApi = similitudApi;
    }

    public async IAsyncEnumerable<IReadOnlyCollection<PropuestaSimilitudDto>>
        CompararTesisNombre(
            string nombre,
            [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var top100 = new List<PropuestaSimilitudDto>();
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

            var tesis = TesisMapper.ToDto(resultado.Items);

            var request = new SimilitudBatchReq
            {
                TextoBase = nombre,
                Textos = tesis
                    .Select(t => t.Nombre)
                    .ToList()
            };

            var similitudes = await _similitudApi.ObtenerSimilitudes(
                request,
                cancellationToken);

            TesisSimilarityMapper.AsignarSimilitudes(
                tesis,
                similitudes);

            top100 = ActualizarTop100(top100, tesis);

            yield return top100.ToList();

            if (page >= resultado.TotalPages)
                yield break;

            page++;
        }
    }

    private static List<PropuestaSimilitudDto> ActualizarTop100(
        List<PropuestaSimilitudDto> top100,
        List<PropuestaSimilitudDto> nuevasTesis)
    {
        return top100
            .Concat(nuevasTesis)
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
