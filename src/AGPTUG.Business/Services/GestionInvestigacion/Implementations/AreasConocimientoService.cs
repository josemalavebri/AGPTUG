namespace AGPTUG.Business.Services.GestionInvestigacion.Implementations;

public class AreasConocimientoService : IAreasConocimientoService
{
    private readonly IAreasConocimientoRepository _repository;
    private readonly IAreasConocimientoBusinessValidator _validator;

    public AreasConocimientoService(
        IAreasConocimientoRepository repository,
        IAreasConocimientoBusinessValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<List<AreaConocimientoResponseDto>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<AreaConocimientoResponseDto?> GetByIdAsync(
        int id)
    {
        var area = await _repository.GetByIdAsync(id);
        _validator.ValidateExists(area);
        return area;
    }

    public async Task<AreaConocimientoResponseDto> CreateAsync(
        AreaConocimientoCreateRequestDto request)
    {
        _validator.ValidateCreate(request);
        _validator.ValidateNameIsUnique(
            await _repository.ExistsByNombreAsync(request.Nombre));

        return await _repository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        var area = await _repository.GetByIdAsync(id);
        _validator.ValidateExists(area);
        _validator.ValidateUpdate(request);
        _validator.ValidateNameIsUnique(
            await _repository.ExistsByNombreAsync(request.Nombre, id));

        var updated = await _repository.UpdateAsync(id, request);
        _validator.ValidateOperationResult(updated);
        return updated;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var area = await _repository.GetByIdAsync(id);
        _validator.ValidateExists(area);
        _validator.ValidateCanDeactivate(
            await _repository.HasPerfilesDocentesAsync(id));

        var deactivated = await _repository.DeactivateAsync(id);
        _validator.ValidateOperationResult(deactivated);
        return deactivated;
    }
}
