namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilDocenteService : IPerfilDocenteService
{
    private readonly IPerfilDocenteRepository _repository;

    public PerfilDocenteService(IPerfilDocenteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PerfilDocenteListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        return await _repository.GetAllAsync(query);
    }

    public async Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return (await _repository.GetByIdAsync(id))
            .RequireFound("El perfil docente no existe.");
    }

    public async Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync()
    {
        return await _repository.GetPersonasDisponiblesAsync();
    }

    public async Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync()
    {
        return await _repository.GetTiposTrabajoTitulacionAsync();
    }

    public async Task<PerfilDocenteResponseDto?> CreateAsync(
        PerfilDocenteCreateRequestDto request)
    {
        var creado = await _repository.CreateAsync(request);
        (creado is not null).RequireCondition(ErrorCode.Conflict,
            "No se pudo asignar el perfil docente.");
        return creado;
    }

    public async Task ReactivarAsync(int personaId, CancellationToken cancellationToken)
    {
        var reactivado = await _repository.ReactivarAsync(personaId, cancellationToken);
        reactivado.RequireCondition(ErrorCode.NotFound,
            "No se encontró un perfil docente para una persona con usuario activo.");
    }

    public async Task<PerfilDocenteResponseDto?> UpdateAsync(
        int id,
        PerfilDocenteUpdateRequestDto request)
    {
        (await _repository.GetByIdAsync(id))
            .RequireFound("El perfil docente no existe.");
        var actualizado = await _repository.UpdateAsync(id, request);
        (actualizado is not null).RequireCondition(ErrorCode.InvalidOperation,
            "No se pudo actualizar el perfil docente.");
        return actualizado;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        (await _repository.GetByIdAsync(id))
            .RequireFound("El perfil docente no existe.");
        var tieneAsignacionesVigentes = await _repository.TieneAsignacionesVigentesAsync(id);
        (!tieneAsignacionesVigentes).RequireCondition(ErrorCode.Conflict,
            "No se puede desactivar un perfil docente con asignaciones vigentes.");
        var eliminado = await _repository.DeleteAsync(id);
        eliminado.RequireCondition(ErrorCode.NotFound, "El perfil docente no existe.");
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
