namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PropuestasService : IPropuestasService
{
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly IEstudiantesRepository _estudianteRepository;
    private readonly ILineasInvestigacionRepository _lineaRepository;
    private readonly IPilotosRepository _pilotoRepository;
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly IPropuestaBusinessValidator _validator;

    public PropuestasService(
        IPropuestasRepository propuestaRepository,
        ICiclosAcademicosRepository cicloRepository,
        IEstudiantesRepository estudianteRepository,
        ILineasInvestigacionRepository lineaRepository,
        IPilotosRepository pilotoRepository,
        IAsignacionesRepository asignacionRepository,
        IPropuestaBusinessValidator validator)
    {
        _propuestaRepository = propuestaRepository;
        _cicloRepository = cicloRepository;
        _estudianteRepository = estudianteRepository;
        _lineaRepository = lineaRepository;
        _pilotoRepository = pilotoRepository;
        _asignacionRepository = asignacionRepository;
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
        _validator.ValidatePilotoSinAntecedente(request.EsPiloto, request.PropuestaPilotoAntecedenteId);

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

        if (request.PropuestaPilotoAntecedenteId is int antecedenteId)
        {
            _validator.ValidatePilotoAntecedente(
                await _propuestaRepository.GetEsPilotoAsync(antecedenteId));
            _validator.ValidatePilotoDisponible(
                await _pilotoRepository.ExistsDisponibleAsync(antecedenteId, cicloVigente!.Id));
            _validator.ValidateNoDerivedProposals(
                await _propuestaRepository.HasDerivedProposalsAsync(antecedenteId));
        }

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
        _validator.ValidatePilotIdentityUnchanged(propuesta!, request);
        if (propuesta!.PropuestaPilotoAntecedenteId is int antecedenteId)
        {
            _validator.ValidatePilotoAntecedente(
                await _propuestaRepository.GetEsPilotoAsync(antecedenteId));
        }

        (propuesta!.VersionActual is not null && propuesta.VersionActual.NumeroVersion < 2)
            .RequireCondition(ErrorCode.Conflict, "La propuesta ya alcanzó el máximo de dos versiones.");
        _validator.ValidateSublineaExists(
            await _lineaRepository.ExistsSublineaAsync(request.SublineaInvestigacionId));
        foreach (var estudianteId in request.EstudiantesIds)
        {
            _validator.ValidateEstudianteExists(await _estudianteRepository.ExistsAsync(estudianteId));
            _validator.ValidateEstudianteDisponible(
                await _propuestaRepository.HasOtherStudentParticipationAsync(
                    estudianteId, propuesta!.CicloAcademicoId, id));
        }

        var updated = await _propuestaRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);
        if (propuesta!.EsPiloto)
            _validator.ValidateNoDerivedProposals(
                await _propuestaRepository.HasDerivedProposalsAsync(id));

        _validator.ValidateNoReviewerAssignment(
            await _asignacionRepository.ExistsByPropuestaAsync(id) ||
            await _asignacionRepository.HasRevisionsByPropuestaAsync(id));

        var deleted = await _propuestaRepository.DeleteAsync(id);

        return deleted;
    }
    
    public async Task<bool> ExistsAsync(int id)
    {
        return await _propuestaRepository.ExistsAsync(id);
    }
}
