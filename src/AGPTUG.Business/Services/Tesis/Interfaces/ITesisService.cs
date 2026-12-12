using AGPTUG.Models.Tesis.Response;

namespace AGPTUG.Business.Services;

public interface ITesisService
{
    IAsyncEnumerable<IReadOnlyCollection<TesisDTORes>>
        CompararTesisNombre(
            string nombre,
            CancellationToken cancellationToken);
}