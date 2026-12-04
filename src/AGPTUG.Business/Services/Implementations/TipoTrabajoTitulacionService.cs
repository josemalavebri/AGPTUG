using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;

namespace AGPTUG.Business.Services.Implementations;

public class TipoTrabajoTitulacionService : ITipoTrabajoTitulacionService
{
    private readonly ITipoTrabajoTitulacionRepository _tipoTrabajoRepository;
    private readonly TipoTrabajoTitulacionBusinessValidator _validator;

    public TipoTrabajoTitulacionService(
        ITipoTrabajoTitulacionRepository tipoTrabajoRepository,
        TipoTrabajoTitulacionBusinessValidator validator)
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
