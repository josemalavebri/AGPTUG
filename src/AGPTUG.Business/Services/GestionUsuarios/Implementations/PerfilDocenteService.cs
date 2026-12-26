

namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilDocenteService : IPerfilDocenteService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IPerfilDocenteRepository _repository;

    public PerfilDocenteService(IPerfilDocenteRepository repository,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _repository = repository;
    }

    public async Task<List<PerfilDocenteListResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Consultar);
        return await _repository.GetAllAsync();
    }

    public async Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Consultar);
        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Consultar);
        return await _repository.GetPersonasDisponiblesAsync();
    }

    public async Task<PerfilDocenteResponseDto?> CreateAsync(
        UsuarioActor actor,
        PerfilDocenteCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Crear);
        return await _repository.CreateAsync(request);
    }

    public async Task<PerfilDocenteResponseDto?> UpdateAsync(
        UsuarioActor actor,
        int id,
        PerfilDocenteUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Editar);
        return await _repository.UpdateAsync(id, request);
    }

    public async Task<bool> DeleteAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.PerfilesDocentes, Accion.Eliminar);
        return await _repository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}