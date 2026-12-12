using AGPTUG.Models.Tesis.Similitud.Response;

namespace AGPTUG.Business.Services.Tesis.Interfaces;

public interface ITesisProgress
{
    Task ActualizarTop100(
        IReadOnlyCollection<TesisDTORes> resultados,
        CancellationToken token);

    Task Finalizar(CancellationToken token);

    Task Cancelar();

    Task Error(string mensaje);
}