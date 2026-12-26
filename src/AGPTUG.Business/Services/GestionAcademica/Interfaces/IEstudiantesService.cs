namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IEstudiantesService
{
    Task<List<EstudianteListResponseDto>> GetAllAsync(UsuarioActor actor,
        EstudianteQueryDto query);

    Task<EstudianteDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<EstudianteResponseDto?> GetByCedulaAsync(UsuarioActor actor,
        string cedula);

    Task<EstudianteResponseDto?> CreateAsync(UsuarioActor actor,
        EstudianteCreateRequestDto request);

    Task<EstudianteResponseDto?> UpdateAsync(UsuarioActor actor,
        int id,
        EstudianteUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByCedulaAsync(string cedula);

    Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId);
}
