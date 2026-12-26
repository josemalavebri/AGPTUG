namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IRevisoresService
{
    Task<List<RevisorListResponseDto>> GetAllAsync(UsuarioActor actor);
    Task<RevisorDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);
}
