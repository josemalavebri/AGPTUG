namespace AGPTUG.Data.Repositories.Interfaces;

public interface IPilotoRepository
{
    Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query);

    Task<List<PilotoListResponseDto>> GetAllCoordinacionAsync();

    Task<PilotoDetailResponseDto?> GetDetailCoordinacionAsync(int id);

    Task<PilotoDetailResponseDto?> GetByIdAsync(int id);

    Task<PilotoDetailResponseDto?> CreateAsync(
        int cicloInicioId,
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}