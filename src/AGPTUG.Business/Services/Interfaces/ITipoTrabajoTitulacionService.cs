using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;

namespace AGPTUG.Business.Services.Interfaces;

public interface ITipoTrabajoTitulacionService
{
    Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync();

    Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(int id);

    Task CreateAsync(TipoTrabajoTitulacionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request);
}
