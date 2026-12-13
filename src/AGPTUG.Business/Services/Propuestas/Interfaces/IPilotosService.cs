namespace AGPTUG.Business.Services.Propuestas.Interfaces;

public interface IPilotosService
{
    Task<List<PilotoListResponseDto>> GetAllAsync();

    Task<PilotoDetailResponseDto?> GetDetailAsync(int id);

    Task<PilotoDetailResponseDto?> CreateAsync(
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}