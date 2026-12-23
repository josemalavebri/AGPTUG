namespace AGPTUG.Business.Services.GestionInvestigacion.Interfaces;

public interface ILineaInvestigacionService
{
    Task<List<LineaInvestigacionListResponseDto>> GetAllAsync();

    Task<List<SublineaInvestigacionResponseDto>> GetAllSublineasAsync(
        CancellationToken cancellationToken);

    Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(int id);

    Task<SublineaInvestigacionResponseDto?> GetSublineaByIdAsync(int id);

    Task<LineaInvestigacionDetailResponseDto?> CreateAsync(
        LineaInvestigacionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        LineaInvestigacionUpdateRequestDto request);

    Task<SublineaInvestigacionResponseDto?> CreateSublineaAsync(
        SublineaInvestigacionCreateRequestDto request);

    Task<bool> UpdateSublineaAsync(
        int id,
        SublineaInvestigacionUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> DeleteSublineaAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsSublineaAsync(int id);
}
