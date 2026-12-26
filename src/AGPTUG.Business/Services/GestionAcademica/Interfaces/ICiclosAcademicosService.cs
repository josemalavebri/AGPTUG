namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface ICiclosAcademicosService
{
    Task<List<CicloAcademicoListResponseDto>> GetAllAsync(UsuarioActor actor,
        CicloAcademicoQueryDto query);

    Task<CicloAcademicoDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync(UsuarioActor actor);

    Task<List<EstadoCicloResponseDto>> GetEstadosAsync(UsuarioActor actor);

    Task CreateAsync(UsuarioActor actor,
        CicloAcademicoCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id, CicloAcademicoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);
    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);
}
