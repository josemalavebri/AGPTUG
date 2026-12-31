namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class EstudiantesService : IEstudiantesService
{
    private readonly IEstudiantesRepository _estudianteRepository;
    private readonly IEstudiantesBusinessValidator _validator;
    private readonly IUsuariosRepository _usuarioRepository;

    public EstudiantesService(
        IEstudiantesRepository estudianteRepository,
        IEstudiantesBusinessValidator validator,
        IUsuariosRepository usuarioRepository)
    {
        _estudianteRepository = estudianteRepository;
        _validator = validator;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync(
        EstudianteQueryDto query)
    {
        return await _estudianteRepository.GetAllAsync(query);
    }

    public async Task<List<EstudianteListResponseDto>> GetParaSelectorAsync(
        string? buscar)
    {
        return await _estudianteRepository.GetParaSelectorAsync(buscar);
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return (await _estudianteRepository.GetByIdAsync(id))
            .RequireFound("El estudiante no existe.");
    }

    public async Task<EstudianteResponseDto?> GetByCedulaAsync(
        string cedula)
    {
        var estudiante =
            await _estudianteRepository.GetByCedulaAsync(cedula);

        return estudiante.RequireFound("El estudiante no existe.");
    }

    public async Task<EstudianteResponseDto?> CreateAsync(
        EstudianteCreateRequestDto request)
    {
        _validator.ValidateCreate(request);
        _validator.ValidatePersonIsNotUser(
            await _usuarioRepository.ExistsByCedulaAsync(request.Cedula));

        var estudiante =
            await _estudianteRepository.CreateAsync(request);

        _validator.ValidateCreateResult(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        (await _estudianteRepository.GetByIdAsync(id))
            .RequireFound("El estudiante no existe.");
        _validator.ValidateUpdate(request);

        var estudianteActualizado =
            await _estudianteRepository.UpdateAsync(id, request);

        return estudianteActualizado.RequireFound("El estudiante no existe.");
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _estudianteRepository.ExistsAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        (await _estudianteRepository.GetByIdAsync(id))
            .RequireFound("El estudiante no existe.");
        var tienePropuestas = await _estudianteRepository.HasProposalsAsync(id);
        (!tienePropuestas).RequireCondition(ErrorCode.Conflict,
            "No se puede desactivar un estudiante que tiene propuestas.");
        var eliminado = await _estudianteRepository.DeleteAsync(id);
        eliminado.RequireCondition(ErrorCode.NotFound, "El estudiante no existe.");
        return true;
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
