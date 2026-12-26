
namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class RevisoresService : IRevisoresService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IRevisoresRepository _revisorRepository;

    public RevisoresService(IRevisoresRepository revisorRepository,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _revisorRepository = revisorRepository;
    }

    public async Task<List<RevisorListResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.Revisores, Accion.Consultar);
        return await _revisorRepository.GetAllAsync();
    }

    public async Task<RevisorDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Revisores, Accion.Consultar);
        return await _revisorRepository.GetByIdAsync(id);
    }
}
