namespace AGPTUG.Business.Services.GestionAcademica.Pilotos.Interfaces;

public interface IPilotosService
{
    Task<List<PilotoListResponseDto>> GetAllAsync(PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetDetailAsync(int id);

    Task<PilotoDetailResponseDto?> CreateAsync(
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}