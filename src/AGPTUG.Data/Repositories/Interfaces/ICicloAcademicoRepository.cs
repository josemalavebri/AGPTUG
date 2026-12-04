using AGPTUG.Models.CiclosAcademicos.Request;
using AGPTUG.Models.CiclosAcademicos.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface ICicloAcademicoRepository
{
    Task<List<CicloAcademicoListResponseDto>> GetAllAsync(
        CicloAcademicoQueryDto query);

    Task<CicloAcademicoDetailResponseDto?> GetByIdAsync(int id);

    Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync();

    Task<List<EstadoCicloResponseDto>> GetEstadosAsync();

    Task CreateAsync(CicloAcademicoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        CicloAcademicoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);
}