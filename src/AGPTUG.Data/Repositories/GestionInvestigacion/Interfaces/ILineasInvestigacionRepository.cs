namespace AGPTUG.Data.Repositories.GestionInvestigacion.Interfaces;

public interface ILineasInvestigacionRepository
{
    Task<List<LineaInvestigacionListResponseDto>> GetAllAsync(OrderQueryDto? query = null);

    Task<List<SublineaInvestigacionResponseDto>> GetAllSublineasAsync(
        CancellationToken cancellationToken);

    Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(int id);

    Task<SublineaInvestigacionResponseDto?> GetSublineaByIdAsync(
        int id);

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

    Task<bool> ExistsByNombreAsync(string nombre, int? excludedId = null);

    Task<bool> ExistsSublineaByNombreAsync(
        int lineaId,
        string nombre,
        int? excludedId = null);

    Task<bool> HasSublineasAsync(int lineaId);

    Task<bool> HasVersionesAsync(int sublineaId);
}
