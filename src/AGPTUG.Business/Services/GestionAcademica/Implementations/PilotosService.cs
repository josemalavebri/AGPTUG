namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PilotosService : IPilotosService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IPilotosRepository _pilotoRepository;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly IPilotosBusinessValidator _validator;

    public PilotosService(
        IPilotosRepository pilotoRepository,
        ICiclosAcademicosRepository cicloRepository,
        IPilotosBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _pilotoRepository = pilotoRepository;
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        UsuarioActor actor,
        PilotoQueryDto query)
    {
        _autorizador.Require(actor, Modulo.Pilotos, Accion.Consultar);
        return await _pilotoRepository.GetAllAsync(query);
    }

    public async Task<PilotoDetailResponseDto?> GetDetailAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Pilotos, Accion.Consultar);
        var piloto = await _pilotoRepository.GetDetailAsync(id);

        _validator.ValidateExists(piloto);

        return piloto;
    }

    public async Task<PilotoDetailResponseDto?> CreateAsync(
        UsuarioActor actor,
        PilotoCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Pilotos, Accion.Crear);
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();

        var piloto = await _pilotoRepository.CreateAsync(
            cicloVigente!.Id,
            request);

        _validator.ValidateCreateResult(piloto);

        return piloto;
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        PilotoUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Pilotos, Accion.Editar);
        var piloto = await _pilotoRepository.GetDetailAsync(id);

        _validator.ValidateExists(piloto);
        _validator.ValidateUpdate(request);

        var updated = await _pilotoRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _pilotoRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByVersionPropuestaAsync(
        int versionPropuestaId)
    {
        return await _pilotoRepository.ExistsByVersionPropuestaAsync(
            versionPropuestaId);
    }
}
