using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Estudiantes.Request;
using AGPTUG.Models.Estudiantes.Response;

namespace AGPTUG.Business.Services.Implementations;

public class EstudianteService : IEstudianteService
{
    private readonly IEstudianteRepository _estudianteRepository;
    private readonly EstudianteBusinessValidator _validator;

    public EstudianteService(
        IEstudianteRepository estudianteRepository,
        EstudianteBusinessValidator validator)
    {
        _estudianteRepository = estudianteRepository;
        _validator = validator;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync(
        EstudianteQueryDto query)
    {
        return await _estudianteRepository.GetAllAsync(query);
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(int id)
    {
        var estudiante = await _estudianteRepository.GetByIdAsync(id);

        _validator.ValidateExists(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> GetByCedulaAsync(string cedula)
    {
        var estudiante =
            await _estudianteRepository.GetByCedulaAsync(cedula);

        _validator.ValidateExistsByCedula(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> CreateAsync(
        EstudianteCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var estudiante =
            await _estudianteRepository.CreateAsync(request);

        _validator.ValidateCreateResult(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudianteExistente =
            await _estudianteRepository.GetByIdAsync(id);

        _validator.ValidateExists(estudianteExistente);
        _validator.ValidateUpdate(request);

        var estudianteActualizado =
            await _estudianteRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(estudianteActualizado);

        return estudianteActualizado;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _estudianteRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _estudianteRepository.ExistsByCedulaAsync(cedula);
    }

    public async Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId)
    {
        return await _estudianteRepository.HasParticipationInCycleAsync(
            estudianteId,
            cicloAcademicoId);
    }
}
