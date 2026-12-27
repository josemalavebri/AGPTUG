namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PropuestasService : IPropuestasService
{
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly IEstudiantesRepository _estudianteRepository;
    private readonly ILineasInvestigacionRepository _lineaRepository;
    private readonly IPilotosRepository _pilotoRepository;
    private readonly IPropuestaBusinessValidator _validator;

    public PropuestasService(
        IPropuestasRepository propuestaRepository,
        ICiclosAcademicosRepository cicloRepository,
        IEstudiantesRepository estudianteRepository,
        ILineasInvestigacionRepository lineaRepository,
        IPilotosRepository pilotoRepository,
        IPropuestaBusinessValidator validator)
    {
        _propuestaRepository = propuestaRepository;
        _cicloRepository = cicloRepository;
        _estudianteRepository = estudianteRepository;
        _lineaRepository = lineaRepository;
        _pilotoRepository = pilotoRepository;
        _validator = validator;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync(
        PropuestaQueryDto query)
    {
        return await _propuestaRepository.GetAllAsync(query);
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(
        int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);

        return propuesta;
    }

    public async Task<PropuestaResponseDto?> CreateAsync(
        PropuestaCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();
        _validator.ValidateCicloVigente(cicloVigente is not null);

        _validator.ValidateSublineaExists(
            await _lineaRepository.ExistsSublineaAsync(request.SublineaInvestigacionId));

        foreach (var estudianteId in request.EstudiantesIds)
        {
            _validator.ValidateEstudianteExists(
                await _estudianteRepository.ExistsAsync(estudianteId));
            _validator.ValidateEstudianteDisponible(
                await _estudianteRepository.HasParticipationInCycleAsync(
                    estudianteId, cicloVigente!.Id));
        }

        if (request.PilotoId.HasValue)
            _validator.ValidatePilotoExists(
                await _pilotoRepository.ExistsAsync(request.PilotoId.Value));

        var propuesta = await _propuestaRepository.CreateAsync(
            cicloVigente!.Id,
            request);

        _validator.ValidateCreateResult(propuesta);

        return propuesta;
    }

    public async Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);
        _validator.ValidateUpdate(request);

        var updated = await _propuestaRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);

        var deleted = await _propuestaRepository.DeleteAsync(id);

        return deleted;
    }
    
    public async Task<bool> ExistsAsync(int id)
    {
        return await _propuestaRepository.ExistsAsync(id);
    }
}
