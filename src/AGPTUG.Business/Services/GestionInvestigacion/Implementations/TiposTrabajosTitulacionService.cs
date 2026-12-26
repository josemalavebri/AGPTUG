namespace AGPTUG.Business.Services.GestionInvestigacion.Implementations;

public class TiposTrabajosTitulacionService : ITiposTrabajosTitulacionService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly ITiposTrabajosTitulacionRepository _tipoTrabajoRepository;
    private readonly ITiposTrabajosTitulacionBusinessValidator _validator;

    public TiposTrabajosTitulacionService(
        ITiposTrabajosTitulacionRepository tipoTrabajoRepository,
        ITiposTrabajosTitulacionBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _tipoTrabajoRepository = tipoTrabajoRepository;
        _validator = validator;
    }

    public async Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.TiposTrabajosTitulacion, Accion.Consultar);
        return await _tipoTrabajoRepository.GetAllAsync();
    }

    public async Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.TiposTrabajosTitulacion, Accion.Consultar);
        var tipoTrabajo = await _tipoTrabajoRepository.GetByIdAsync(id);

        _validator.ValidateExists(tipoTrabajo);

        return tipoTrabajo;
    }

    public async Task CreateAsync(
        UsuarioActor actor,
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.TiposTrabajosTitulacion, Accion.Crear);
        _validator.ValidateCreate(request);

        await _tipoTrabajoRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.TiposTrabajosTitulacion, Accion.Editar);
        var tipoTrabajo = await _tipoTrabajoRepository.GetByIdAsync(id);

        _validator.ValidateExists(tipoTrabajo);
        _validator.ValidateUpdate(request);

        var updated = await _tipoTrabajoRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }
}
