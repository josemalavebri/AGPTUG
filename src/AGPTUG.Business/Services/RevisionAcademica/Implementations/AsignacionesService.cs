namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class AsignacionesService : IAsignacionesService
{
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IAsignacionesBusinessValidator _validator;

    public AsignacionesService(
        IAsignacionesRepository asignacionRepository,
        IPropuestasRepository propuestaRepository,
        IUsuariosRepository usuarioRepository,
        IAsignacionesBusinessValidator validator)
    {
        _asignacionRepository = asignacionRepository;
        _propuestaRepository = propuestaRepository;
        _usuarioRepository = usuarioRepository;
        _validator = validator;
    }

    public async Task<List<AsignacionListResponseDto>> GetAllAsync(
        AsignacionQueryDto query)
    {
        return await _asignacionRepository.GetAllAsync(query);
    }

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        var asignacion = await _asignacionRepository.GetByIdAsync(id);

        _validator.ValidateExists(asignacion);

        return asignacion;
    }

    public async Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(
        int propuestaId)
    {
        var asignacion =
            await _asignacionRepository.GetByPropuestaAsync(propuestaId);

        _validator.ValidatePropuestaExists(asignacion);

        return asignacion;
    }

    public async Task<AsignacionDetailResponseDto?> CreateAsync(
        AsignacionCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var propuestaExists =
            await _propuestaRepository.ExistsAsync(request.PropuestaId);
        _validator.ValidatePropuestaExists(propuestaExists);

        _validator.ValidateNoAsignacion(
            await _asignacionRepository.ExistsByPropuestaAsync(request.PropuestaId));

        var usuarioExists =
            await _usuarioRepository.ExistsAsync(request.UsuarioId);
        _validator.ValidateUsuarioExists(usuarioExists);

        _validator.ValidateRevisorActivo(
            await _usuarioRepository.ExistsActiveReviewerAsync(request.UsuarioId));

        var asignacion =
            await _asignacionRepository.CreateAsync(request);

        _validator.ValidateCreateResult(asignacion);

        return asignacion;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _asignacionRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByPropuestaAsync(int propuestaId)
    {
        return await _asignacionRepository.ExistsByPropuestaAsync(
            propuestaId);
    }
}
