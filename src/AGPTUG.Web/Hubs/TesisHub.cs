/* namespace AGPTUG.Web.Hubs;

public class TesisHub : Hub
{
    private readonly ITesisService _tesisService;

    public TesisHub(ITesisService tesisService) => _tesisService = tesisService;

    public Task BuscarTesis(string nombre)
    {
        var connectionId = Context.ConnectionId;
        var cts = new CancellationTokenSource();
        CancelacionBusqueda.Tokens[connectionId] = cts;

        _ = Task.Run(async () =>
        {
            try
            {
                await _tesisService.CompararTesisNombre(nombre, connectionId, cts.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Algo salío mal");
            }
            finally
            {
                CancelacionBusqueda.Tokens.TryRemove(connectionId, out _);
            }
        });

        return Task.CompletedTask;
    }

    // cancelar bien
    public Task CancelarBusqueda()
    {
        if (CancelacionBusqueda.Tokens.TryGetValue(Context.ConnectionId, out var cts))
        {
            cts.Cancel();
        }

        return Task.CompletedTask;
    }

    public string ObtenerConnectionId() => Context.ConnectionId;
}
 */