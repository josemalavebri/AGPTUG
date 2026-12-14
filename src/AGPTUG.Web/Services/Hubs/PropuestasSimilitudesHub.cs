

namespace AGPTUG.Web.Services.Hubs;

public class PropuestasHistoricasHub : Hub
{
    private readonly IPropuestasSimilitudesService _PropuestasService;
    private readonly BusquedaCancellationManager _cancellationManager;

    public PropuestasHistoricasHub(
        IPropuestasSimilitudesService propuestasService,
        BusquedaCancellationManager cancellationManager)
    {
        _PropuestasService = propuestasService;
        _cancellationManager = cancellationManager;
    }

    public async Task CompararPropuestasNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await Clients.Caller.SendAsync(
                "ErrorBusqueda",
                "Debe proporcionar un nombre para comparar.");

            return;
        }

        var connectionId = Context.ConnectionId;

        if (!_cancellationManager.Iniciar(
            connectionId,
            Context.ConnectionAborted,
            out var source))
        {
            await Clients.Caller.SendAsync(
                "ErrorBusqueda",
                "Ya existe una búsqueda en ejecución.");

            return;
        }

        try
        {
            await foreach (var resultados in
                _PropuestasService.CompararPropuestasNombre(
                    nombre.Trim(),
                    source.Token))
            {
                await Clients.Caller.SendAsync(
                    "ActualizarTop100",
                    resultados,
                    source.Token);
            }

            if (!Context.ConnectionAborted.IsCancellationRequested)
            {
                await Clients.Caller.SendAsync(
                    "ProcesoFinalizado");
            }
        }
        catch (OperationCanceledException)
        {
            if (!Context.ConnectionAborted.IsCancellationRequested)
            {
                await Clients.Caller.SendAsync(
                    "ProcesoCancelado");
            }
        }
        catch (Exception)
        {
            if (!Context.ConnectionAborted.IsCancellationRequested)
            {
                await Clients.Caller.SendAsync(
                    "ErrorBusqueda",
                    "Ocurrió un error durante la comparación de las propuestas.");
            }
        }
        finally
        {
            _cancellationManager.Finalizar(connectionId);
        }
    }

    public async Task CancelarBusqueda()
    {
        var cancelada = _cancellationManager.Cancelar(
            Context.ConnectionId);

        if (!cancelada)
        {
            await Clients.Caller.SendAsync(
                "ErrorBusqueda",
                "No existe una búsqueda activa para cancelar.");
        }
    }
}
