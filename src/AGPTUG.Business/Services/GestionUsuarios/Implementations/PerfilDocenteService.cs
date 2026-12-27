

using AGPTUG.Business.Common.Extensions;

namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilDocenteService : IPerfilDocenteService
{
    private readonly IPerfilDocenteRepository _repository;

    public PerfilDocenteService(IPerfilDocenteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PerfilDocenteListResponseDto>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return (await _repository.GetByIdAsync(id))
            .EnsureFound("El perfil docente no existe.");
    }

    public async Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync()
    {
        return await _repository.GetPersonasDisponiblesAsync();
    }

    public async Task<PerfilDocenteResponseDto?> CreateAsync(
        PerfilDocenteCreateRequestDto request)
    {
        var creado = await _repository.CreateAsync(request);
        (creado is not null).Ensure(ErrorCode.Conflict,
            "No se pudo asignar el perfil docente.");
        return creado;
    }

    public async Task<PerfilDocenteResponseDto?> UpdateAsync(
        int id,
        PerfilDocenteUpdateRequestDto request)
    {
        (await _repository.GetByIdAsync(id))
            .EnsureFound("El perfil docente no existe.");
        var actualizado = await _repository.UpdateAsync(id, request);
        (actualizado is not null).Ensure(ErrorCode.InvalidOperation,
            "No se pudo actualizar el perfil docente.");
        return actualizado;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        (await _repository.GetByIdAsync(id))
            .EnsureFound("El perfil docente no existe.");
        var eliminado = await _repository.DeleteAsync(id);
        eliminado.Ensure(ErrorCode.NotFound, "El perfil docente no existe.");
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
