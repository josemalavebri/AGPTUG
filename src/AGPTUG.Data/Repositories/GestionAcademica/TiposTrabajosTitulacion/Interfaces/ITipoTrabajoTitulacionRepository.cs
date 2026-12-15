namespace AGPTUG.Data.Repositories.GestionAcademica.TiposTrabajosTitulacion.Interfaces;

public interface ITiposTrabajosTitulacionRepository
{
    Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync();

    Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(int id);

    Task CreateAsync(TipoTrabajoTitulacionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request);
}