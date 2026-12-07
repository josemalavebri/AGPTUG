namespace AGPTUG.Business.Services.Interfaces;

public interface IPilotoService
{
    Task<List<PilotoListResponseDto>> GetAllAsync(PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetByIdAsync(int id);

    Task<List<PilotoListResponseDto>> GetAllCoordinacionAsync();

    Task<PilotoDetailResponseDto?> GetDetailCoordinacionAsync(int id);

    Task<PilotoDetailResponseDto?> CreateAsync(
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(int id, PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}
