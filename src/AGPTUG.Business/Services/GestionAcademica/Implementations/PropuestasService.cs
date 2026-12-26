namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PropuestasService : IPropuestasService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IPropuestasRepository _propuestaRepository;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly IPropuestaBusinessValidator _validator;

    public PropuestasService(
        IPropuestasRepository propuestaRepository,
        ICiclosAcademicosRepository cicloRepository,
        IPropuestaBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _propuestaRepository = propuestaRepository;
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync(
        UsuarioActor actor,
        PropuestaQueryDto query)
    {
        _autorizador.Require(actor, Modulo.Propuestas, Accion.Consultar);
        return await _propuestaRepository.GetAllAsync(query);
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Propuestas, Accion.Consultar);
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);

        return propuesta;
    }

    public async Task<PropuestaResponseDto?> CreateAsync(
        UsuarioActor actor,
        PropuestaCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Propuestas, Accion.Crear);
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();

        // El validator verificará que exista un ciclo vigente.
        var propuesta = await _propuestaRepository.CreateAsync(
            cicloVigente!.Id,
            request);

        _validator.ValidateCreateResult(propuesta);

        return propuesta;
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        PropuestaUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Propuestas, Accion.Editar);
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);
        _validator.ValidateUpdate(request);

        var updated = await _propuestaRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> DeleteAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Propuestas, Accion.Eliminar);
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
