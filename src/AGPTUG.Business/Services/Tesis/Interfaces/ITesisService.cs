using AGPTUG.Models.Tesis.Similitud.Response;

namespace AGPTUG.Business.Services.Tesis.Interfaces;

public interface ITesisService
{
    IAsyncEnumerable<IReadOnlyCollection<TesisDTORes>>
        CompararTesisNombre(
            string nombre,
            CancellationToken cancellationToken);
}