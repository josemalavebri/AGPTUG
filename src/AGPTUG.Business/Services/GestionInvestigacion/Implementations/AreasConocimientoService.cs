namespace AGPTUG.Business.Services.GestionInvestigacion.Implementations;

public class AreasConocimientoService : IAreasConocimientoService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IAreasConocimientoRepository _repository;
    private readonly IAreasConocimientoBusinessValidator _validator;

    public AreasConocimientoService(
        IAreasConocimientoRepository repository,
        IAreasConocimientoBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _repository = repository;
        _validator = validator;
    }

    public async Task<List<AreaConocimientoResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.AreasConocimiento, Accion.Consultar);
        return await _repository.GetAllAsync();
    }

    public async Task<AreaConocimientoResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.AreasConocimiento, Accion.Consultar);
        var area = await _repository.GetByIdAsync(id);
        _validator.ValidateExists(area);
        return area;
    }

    public async Task<AreaConocimientoResponseDto> CreateAsync(
        UsuarioActor actor,
        AreaConocimientoCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.AreasConocimiento, Accion.Crear);
        _validator.ValidateCreate(request);
        _validator.ValidateNameIsUnique(
            await _repository.ExistsByNombreAsync(request.Nombre));

        return await _repository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.AreasConocimiento, Accion.Editar);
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
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.AreasConocimiento, Accion.Eliminar);
        var area = await _repository.GetByIdAsync(id);
        _validator.ValidateExists(area);
        _validator.ValidateCanDeactivate(
            await _repository.HasPerfilesDocentesAsync(id));

        var deactivated = await _repository.DeactivateAsync(id);
        _validator.ValidateOperationResult(deactivated);
        return deactivated;
    }
}
