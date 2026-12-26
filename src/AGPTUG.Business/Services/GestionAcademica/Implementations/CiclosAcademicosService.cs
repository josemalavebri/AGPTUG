namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class CiclosAcademicosService : ICiclosAcademicosService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly ICiclosAcademicosBusinessValidator _validator;

    public CiclosAcademicosService(
        ICiclosAcademicosRepository cicloRepository,
        ICiclosAcademicosBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<CicloAcademicoListResponseDto>> GetAllAsync(
        UsuarioActor actor,
        CicloAcademicoQueryDto query)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Consultar);
        return await _cicloRepository.GetAllAsync(query);
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Consultar);
        var ciclo = await _cicloRepository.GetByIdAsync(id);
        _validator.ValidateExists(ciclo);
        return ciclo;
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Consultar);
        var ciclo = await _cicloRepository.GetVigenteAsync();
        _validator.ValidateVigente(ciclo);
        return ciclo;
    }

    public async Task<List<EstadoCicloResponseDto>> GetEstadosAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Consultar);
        return await _cicloRepository.GetEstadosAsync();
    }

    public async Task CreateAsync(
        UsuarioActor actor,
        CicloAcademicoCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Crear);
        _validator.ValidateCreate(request);

        await _cicloRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Editar);
        var ciclo = await _cicloRepository.GetByIdAsync(id);

        _validator.ValidateExists(ciclo);
        _validator.ValidateUpdate(request);

        var updated = await _cicloRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _cicloRepository.ExistsAsync(id);
    }

    public async Task<bool> DeleteAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.CiclosAcademicos, Accion.Eliminar);
        return await _cicloRepository.DeleteAsync(id);
    }
}
