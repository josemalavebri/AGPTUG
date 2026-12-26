namespace AGPTUG.Business.Services.GestionInvestigacion.Implementations;

public class LineaInvestigacionService : ILineaInvestigacionService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly ILineasInvestigacionRepository _lineaRepository;
    private readonly ILineasInvestigacionesBusinessValidator _validator;

    public LineaInvestigacionService(
        ILineasInvestigacionRepository lineaRepository,
        ILineasInvestigacionesBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _lineaRepository = lineaRepository;
        _validator = validator;
    }

    public async Task<List<LineaInvestigacionListResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Consultar);
        return await _lineaRepository.GetAllAsync();
    }

    public async Task<List<SublineaInvestigacionResponseDto>>
        GetAllSublineasAsync(
        UsuarioActor actor,
        CancellationToken cancellationToken)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Consultar);
        return await _lineaRepository.GetAllSublineasAsync(cancellationToken);
    }

    public async Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Consultar);
        var linea = await _lineaRepository.GetByIdAsync(id);

        _validator.ValidateExists(linea);

        return linea;
    }

    public async Task<SublineaInvestigacionResponseDto?> GetSublineaByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Consultar);
        var sublinea = await _lineaRepository.GetSublineaByIdAsync(id);

        _validator.ValidateSublineaExists(sublinea);

        return sublinea;
    }

    public async Task<LineaInvestigacionDetailResponseDto?> CreateAsync(
        UsuarioActor actor,
        LineaInvestigacionCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Crear);
        _validator.ValidateCreate(request);
        _validator.ValidateLineaNameIsUnique(
            await _lineaRepository.ExistsByNombreAsync(request.Nombre));

        return await _lineaRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Editar);
        var linea = await _lineaRepository.GetByIdAsync(id);

        _validator.ValidateExists(linea);
        _validator.ValidateUpdate(request);
        _validator.ValidateLineaNameIsUnique(
            await _lineaRepository.ExistsByNombreAsync(request.Nombre, id));

        var updated = await _lineaRepository.UpdateAsync(id, request);

        _validator.ValidateOperationResult(updated);

        return updated;
    }

    public async Task<SublineaInvestigacionResponseDto?> CreateSublineaAsync(
        UsuarioActor actor,
        SublineaInvestigacionCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Crear);
        _validator.ValidateCreateSublinea(request);
        _validator.ValidateLineaExists(
            await _lineaRepository.ExistsAsync(request.LineaInvestigacionId));
        _validator.ValidateSublineaNameIsUnique(
            await _lineaRepository.ExistsSublineaByNombreAsync(
                request.LineaInvestigacionId,
                request.Nombre));

        return await _lineaRepository.CreateSublineaAsync(request);
    }

    public async Task<bool> UpdateSublineaAsync(
        UsuarioActor actor,
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Editar);
        var sublinea = await _lineaRepository.GetSublineaByIdAsync(id);

        _validator.ValidateSublineaExists(sublinea);
        _validator.ValidateUpdateSublinea(request);
        _validator.ValidateLineaExists(
            await _lineaRepository.ExistsAsync(request.LineaInvestigacionId));
        _validator.ValidateSublineaNameIsUnique(
            await _lineaRepository.ExistsSublineaByNombreAsync(
                request.LineaInvestigacionId,
                request.Nombre,
                id));

        var updated =
            await _lineaRepository.UpdateSublineaAsync(id, request);

        _validator.ValidateOperationResult(updated);

        return updated;
    }

    public async Task<bool> DeleteAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Eliminar);
        var linea = await _lineaRepository.GetByIdAsync(id);
        _validator.ValidateExists(linea);
        _validator.ValidateCanDeleteLinea(await _lineaRepository.HasSublineasAsync(id));

        var deleted = await _lineaRepository.DeleteAsync(id);
        _validator.ValidateOperationResult(deleted);
        return deleted;
    }


    public async Task<bool> DeleteSublineaAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.LineasInvestigacion, Accion.Eliminar);
        var sublinea = await _lineaRepository.GetSublineaByIdAsync(id);
        _validator.ValidateSublineaExists(sublinea);
        _validator.ValidateCanDeleteSublinea(await _lineaRepository.HasVersionesAsync(id));

        var deleted = await _lineaRepository.DeleteSublineaAsync(id);
        _validator.ValidateOperationResult(deleted);
        return deleted;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _lineaRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsSublineaAsync(int id)
    {
        return await _lineaRepository.ExistsSublineaAsync(id);
    }
}
