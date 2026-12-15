namespace AGPTUG.Business.Services.GestionAcademica.TiposTrabajosTitulacion.Interfaces;

public interface ITiposTrabajosTitulacionService
{
    Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync();

    Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(int id);

    Task CreateAsync(TipoTrabajoTitulacionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request);
}
