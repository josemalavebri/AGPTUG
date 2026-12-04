using AGPTUG.Models.Estudiantes.Request;
using AGPTUG.Models.Estudiantes.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IEstudianteRepository
{
    Task<List<EstudianteListResponseDto>> GetAllAsync(
        EstudianteQueryDto query);

    Task<EstudianteDetailResponseDto?> GetByIdAsync(int id);

    Task<EstudianteResponseDto?> GetByCedulaAsync(string cedula);

    Task<EstudianteResponseDto?> CreateAsync(
        EstudianteCreateRequestDto request);

    Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByCedulaAsync(string cedula);

    Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId);
}