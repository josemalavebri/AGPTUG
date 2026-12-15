namespace AGPTUG.Business.Services.GestionAcademica.TiposTrabajosTitulacion.Implementations;

public class TiposTrabajosTitulacionService : ITiposTrabajosTitulacionService
{
    private readonly ITiposTrabajosTitulacionRepository _tipoTrabajoRepository;
    private readonly TiposTrabajosTitulacionBusinessValidator _validator;

    public TiposTrabajosTitulacionService(
        ITiposTrabajosTitulacionRepository tipoTrabajoRepository,
        TiposTrabajosTitulacionBusinessValidator validator)
    {
        _tipoTrabajoRepository = tipoTrabajoRepository;
        _validator = validator;
    }

    public async Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync()
    {
        return await _tipoTrabajoRepository.GetAllAsync();
    }

    public async Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        var tipoTrabajo = await _tipoTrabajoRepository.GetByIdAsync(id);

        _validator.ValidateExists(tipoTrabajo);

        return tipoTrabajo;
    }

    public async Task CreateAsync(
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        await _tipoTrabajoRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        var tipoTrabajo = await _tipoTrabajoRepository.GetByIdAsync(id);

        _validator.ValidateExists(tipoTrabajo);
        _validator.ValidateUpdate(request);

        var updated = await _tipoTrabajoRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }
}
