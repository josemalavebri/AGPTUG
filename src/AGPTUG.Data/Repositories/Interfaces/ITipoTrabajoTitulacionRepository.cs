using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface ITipoTrabajoTitulacionRepository
{
    Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync();

    Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(int id);

    Task CreateAsync(TipoTrabajoTitulacionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request);
}