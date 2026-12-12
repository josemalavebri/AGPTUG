using System.Collections.Concurrent;

namespace AGPTUG.Web.Services;

public class BusquedaCancellationManager
{
    private readonly ConcurrentDictionary<
        string,
        CancellationTokenSource> _tokens = new();

    public bool Iniciar(
        string connectionId,
        CancellationToken connectionToken,
        out CancellationTokenSource source)
    {
        source = CancellationTokenSource
            .CreateLinkedTokenSource(connectionToken);

        if (_tokens.TryAdd(connectionId, source))
            return true;

        source.Dispose();
        source = null!;

        return false;
    }

    public bool Cancelar(string connectionId)
    {
        if (!_tokens.TryGetValue(connectionId, out var source))
            return false;

        try
        {
            source.Cancel();
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    public void Finalizar(string connectionId)
    {
        if (_tokens.TryRemove(connectionId, out var source))
            source.Dispose();
    }
}