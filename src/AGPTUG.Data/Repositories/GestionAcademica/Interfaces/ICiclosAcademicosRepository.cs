namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface ICiclosAcademicosRepository
{
    Task<List<CicloAcademicoListResponseDto>> GetAllAsync(
        CicloAcademicoQueryDto query);

    Task<List<CicloAcademicoDetailResponseDto>> GetByIdAsync(int id);

    Task<List<CicloAcademicoDetailResponseDto>> GetVigenteAsync();

    Task<List<EstadoCicloResponseDto>> GetEstadosAsync();

    Task CreateAsync(CicloAcademicoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        CicloAcademicoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);
    Task<bool> DeleteAsync(int id);
}
