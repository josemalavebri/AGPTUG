namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class AsignacionesService : IAsignacionesService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IAsignacionesBusinessValidator _validator;

    public AsignacionesService(
        IAsignacionesRepository asignacionRepository,
        IPropuestasRepository propuestaRepository,
        IUsuariosRepository usuarioRepository,
        IAsignacionesBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _asignacionRepository = asignacionRepository;
        _propuestaRepository = propuestaRepository;
        _usuarioRepository = usuarioRepository;
        _validator = validator;
    }

    public async Task<List<AsignacionListResponseDto>> GetAllAsync(
        UsuarioActor actor,
        AsignacionQueryDto query)
    {
        _autorizador.Require(actor, Modulo.Asignaciones, Accion.Consultar);
        return await _asignacionRepository.GetAllAsync(query);
    }

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Asignaciones, Accion.Consultar);
        var asignacion = await _asignacionRepository.GetByIdAsync(id);

        _validator.ValidateExists(asignacion);

        return asignacion;
    }

    public async Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(
        UsuarioActor actor,
        int propuestaId)
    {
        _autorizador.Require(actor, Modulo.Asignaciones, Accion.Consultar);
        var asignacion =
            await _asignacionRepository.GetByPropuestaAsync(propuestaId);

        _validator.ValidatePropuestaExists(asignacion);

        return asignacion;
    }

    public async Task<AsignacionDetailResponseDto?> CreateAsync(
        UsuarioActor actor,
        AsignacionCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Asignaciones, Accion.Crear);
        var propuestaExists =
            await _propuestaRepository.ExistsAsync(request.PropuestaId);

        var usuarioExists =
            await _usuarioRepository.ExistsAsync(request.UsuarioId);

        _validator.ValidateCreate(request);

        // La validación de existencia de propuesta y usuario,
        // así como sus condiciones de negocio, se implementará
        // en AsignacionBusinessValidator.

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
