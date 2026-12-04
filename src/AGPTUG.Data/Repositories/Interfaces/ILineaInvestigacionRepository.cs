using AGPTUG.Models.Investigacion.Request;
using AGPTUG.Models.Investigacion.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface ILineaInvestigacionRepository
{
    Task<List<LineaInvestigacionListResponseDto>> GetAllAsync();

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

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsSublineaAsync(int id);
}