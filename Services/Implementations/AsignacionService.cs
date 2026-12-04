using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Asignaciones.Request;
using AGPTUG.Models.Asignaciones.Response;

namespace AGPTUG.Business.Services.Implementations;

public class AsignacionService : IAsignacionService
{
    private readonly IAsignacionRepository _asignacionRepository;
    private readonly IPropuestaRepository _propuestaRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly AsignacionBusinessValidator _validator;

    public AsignacionService(
        IAsignacionRepository asignacionRepository,
        IPropuestaRepository propuestaRepository,
        IUsuarioRepository usuarioRepository,
        AsignacionBusinessValidator validator)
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

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(int id)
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
