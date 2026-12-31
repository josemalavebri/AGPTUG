namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IEstudiantesRepository
{
    Task<List<EstudianteListResponseDto>> GetAllAsync(EstudianteQueryDto query);

    Task<List<EstudianteListResponseDto>> GetParaSelectorAsync(string? buscar);

    Task<EstudianteDetailResponseDto?> GetByIdAsync(int id);

    Task<EstudianteResponseDto?> GetByCedulaAsync(string cedula);

    Task<EstudianteResponseDto?> CreateAsync(
        EstudianteCreateRequestDto request);

    Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByCedulaAsync(string cedula);

    Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId);

    Task<bool> HasProposalsAsync(int estudianteId);
}
