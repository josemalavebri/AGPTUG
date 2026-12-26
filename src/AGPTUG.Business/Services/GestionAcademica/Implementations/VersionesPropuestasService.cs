namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class VersionesPropuestasService : IVersionesPropuestasService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IVersionesPropuestasRepository _versionRepository;
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly IVersionesPropuestasBusinessValidator _validator;

    public VersionesPropuestasService(
        IVersionesPropuestasRepository versionRepository,
        IPropuestasRepository propuestaRepository,
        IVersionesPropuestasBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _versionRepository = versionRepository;
        _propuestaRepository = propuestaRepository;
        _validator = validator;
    }

    public async Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(
        UsuarioActor actor,
        int propuestaId)
    {
        _autorizador.Require(actor, Modulo.VersionesPropuestas, Accion.Consultar);
        var propuestaExists =
            await _propuestaRepository.ExistsAsync(propuestaId);

        _validator.ValidateProposalExists(propuestaExists);

        return await _versionRepository.GetAllByPropuestaAsync(propuestaId);
    }

    public async Task<VersionPropuestaResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.VersionesPropuestas, Accion.Consultar);
        var version = await _versionRepository.GetByIdAsync(id);

        _validator.ValidateExists(version);

        return version;
    }

    public async Task<VersionPropuestaResponseDto?> CreateAsync(
        UsuarioActor actor,
        int propuestaId,
        VersionPropuestaCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.VersionesPropuestas, Accion.Crear);
        var propuestaExists =
            await _propuestaRepository.ExistsAsync(propuestaId);

        _validator.ValidateProposalExists(propuestaExists);
        _validator.ValidateCreate(request);

        var hasCurrentVersion =
            await _versionRepository.HasCurrentVersionAsync(propuestaId);

        _validator.ValidateHasCurrentVersion(hasCurrentVersion);

        var version = await _versionRepository.CreateAsync(
            propuestaId,
            request);

        _validator.ValidateCreateResult(version);

        return version;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _versionRepository.ExistsAsync(id);
    }

    public async Task<bool> HasCurrentVersionAsync(int propuestaId)
    {
        return await _versionRepository.HasCurrentVersionAsync(propuestaId);
    }
}
