/* using System.Globalization;

namespace SSS.Business.Services;

public class TesisService : ITesisService
{
    private readonly ITesisApiClient _tesisApi;
    private readonly ISimilitudApiClient _similitudApi;
    private readonly IHubContext<TesisHub> _hub;

    private const int PAGE_SIZE = 1000;
    private const int TOP_SIZE = 100;

    public TesisService(
        ITesisApiClient tesisApi,
        ISimilitudApiClient similitudApi,
        IHubContext<TesisHub> hub)
    {
        _tesisApi = tesisApi;
        _similitudApi = similitudApi;
        _hub = hub;
    }

    public async Task CompararTesisNombre(
        string nombre,
        string connectionId,
        CancellationToken token)
    {
        try
        {
            int currentPage = 1;

            var top100 = new List<TesisDTORes>();

            while (true)
            {
                token.ThrowIfCancellationRequested();

                // ====================================================
                // OBTENER PÁGINA
                // ====================================================

                var paginaActual = await _tesisApi.ObtenerPagina(
                    currentPage,
                    PAGE_SIZE,
                    token);

                Console.WriteLine(
                    $"[DEBUG][P{currentPage}] " +
                    $"TesisAPI -> tesis={paginaActual?.Count ?? -1}");

                if (paginaActual == null)
                {
                    Console.WriteLine(
                        $"[ERROR][P{currentPage}] " +
                        "TesisAPI devolvió NULL.");

                    throw new Exception(
                        $"TesisAPI devolvió null en página {currentPage}.");
                }

                if (!paginaActual.Any())
                {
                    Console.WriteLine(
                        $"[DEBUG][P{currentPage}] " +
                        "No hay más tesis.");

                    break;
                }

                // ====================================================
                // EXTRAER NOMBRES
                // ====================================================

                var nombres = paginaActual
                    .Select(t => t.Nombre)
                    .ToList();

                // ====================================================
                // PIPELINE COMPLETO
                //
                // MiniLM
                //      ↓
                // candidatos >= 60%
                //      ↓
                // MPNet
                //      ↓
                // resultados finales
                // ====================================================

                var resultados =
                    await _similitudApi.ObtenerSimilitudes(
                        nombre,
                        nombres,
                        token);

                Console.WriteLine(
                    $"[DEBUG][P{currentPage}] " +
                    $"SimilitudAPI -> resultados={resultados?.Count ?? -1}");

                if (resultados == null)
                {
                    Console.WriteLine(
                        $"[ERROR][P{currentPage}] " +
                        "SimilitudAPI devolvió NULL.");

                    throw new Exception(
                        $"SimilitudAPI devolvió null en página {currentPage}.");
                }

                // ====================================================
                // ASIGNAR SIMILITUDES
                // ====================================================

                TesisSimilarityMapper.AsignarSimilitudes(
                    paginaActual,
                    resultados);

                var conSimilitud = paginaActual.Count(
                    t => !string.IsNullOrWhiteSpace(
                        t.PorcentajeSimilitud));

                Console.WriteLine(
                    $"[DEBUG][P{currentPage}] " +
                    $"Asignación -> resultados={resultados.Count}, " +
                    $"tesisConSimilitud={conSimilitud}");

                // ====================================================
                // TOP 100
                // ====================================================

                top100 = ActualizarTop100(
                    top100,
                    paginaActual);

                Console.WriteLine(
                    $"[DEBUG][P{currentPage}] " +
                    $"TOP100 -> {top100.Count}");

                // ====================================================
                // ENVIAR AL FRONT
                // ====================================================

                await _hub.Clients.Client(connectionId)
                    .SendAsync(
                        "ActualizarTop100",
                        top100,
                        token);

                // ====================================================
                // SIGUIENTE PÁGINA
                // ====================================================

                currentPage++;
            }

            // ====================================================
            // FINALIZADO
            // ====================================================

            Console.WriteLine(
                "[TesisService] PROCESO FINALIZADO CORRECTAMENTE.");

            await _hub.Clients.Client(connectionId)
                .SendAsync(
                    "ProcesoFinalizado",
                    cancellationToken: token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "[TesisService] PROCESO CANCELADO.");

            await _hub.Clients.Client(connectionId)
                .SendAsync(
                    "ProcesoCancelado");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"[ERROR][TesisService] " +
                $"{ex.GetType().Name}: {ex.Message}");

            Console.WriteLine(ex.StackTrace);

            await _hub.Clients.Client(connectionId)
                .SendAsync(
                    "ErrorBusqueda",
                    ex.Message);
        }
    }


    // ============================================================
    // TOP 100
    // ============================================================

    private List<TesisDTORes> ActualizarTop100(
        List<TesisDTORes> top100,
        List<TesisDTORes> nuevasTesis)
    {
        return top100
            .Concat(
                nuevasTesis.Where(
                    t => !string.IsNullOrWhiteSpace(
                        t.PorcentajeSimilitud)))
            .OrderByDescending(
                t => ObtenerPorcentaje(
                    t.PorcentajeSimilitud))
            .Take(TOP_SIZE)
            .ToList();
    }


    // ============================================================
    // PORCENTAJE
    // ============================================================

    private double ObtenerPorcentaje(string porcentaje)
    {
        if (string.IsNullOrWhiteSpace(porcentaje))
            return 0;

        return double.Parse(
            porcentaje
                .Replace("%", "")
                .Replace(",", "."),
            CultureInfo.InvariantCulture);
    }
}
 */