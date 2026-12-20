namespace AGPTUG.Data.Repositories.GestionAcademica.Pilotos.Interfaces;

public interface IPilotosRepository
{
    Task<List<PilotoListResponseDto>> GetAllAsync(PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetDetailAsync(int id);

    Task<PilotoDetailResponseDto?> CreateAsync(
        int cicloInicioId,
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}