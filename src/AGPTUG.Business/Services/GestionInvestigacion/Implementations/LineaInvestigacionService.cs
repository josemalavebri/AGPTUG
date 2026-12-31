namespace AGPTUG.Business.Services.GestionInvestigacion.Implementations;

public class LineaInvestigacionService : ILineaInvestigacionService
{
    private readonly ILineasInvestigacionRepository _lineaRepository;
    private readonly ILineasInvestigacionesBusinessValidator _validator;

    public LineaInvestigacionService(
        ILineasInvestigacionRepository lineaRepository,
        ILineasInvestigacionesBusinessValidator validator)
    {
        _lineaRepository = lineaRepository;
        _validator = validator;
    }

    public async Task<List<LineaInvestigacionListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        return await _lineaRepository.GetAllAsync(query);
    }

    public async Task<List<SublineaInvestigacionResponseDto>>
        GetAllSublineasAsync(
        CancellationToken cancellationToken)
    {
        return await _lineaRepository.GetAllSublineasAsync(cancellationToken);
    }

    public async Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);

        _validator.ValidateExists(linea);

        return linea;
    }

    public async Task<SublineaInvestigacionResponseDto?> GetSublineaByIdAsync(
        int id)
    {
        var sublinea = await _lineaRepository.GetSublineaByIdAsync(id);

        _validator.ValidateSublineaExists(sublinea);

        return sublinea;
    }

    public async Task<LineaInvestigacionDetailResponseDto?> CreateAsync(
        LineaInvestigacionCreateRequestDto request)
    {
        _validator.ValidateCreate(request);
        _validator.ValidateLineaNameIsUnique(
            await _lineaRepository.ExistsByNombreAsync(request.Nombre));

        return await _lineaRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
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
        SublineaInvestigacionCreateRequestDto request)
    {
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
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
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
        int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);
        _validator.ValidateExists(linea);
        _validator.ValidateCanDeleteLinea(await _lineaRepository.HasSublineasAsync(id));

        var deleted = await _lineaRepository.DeleteAsync(id);
        _validator.ValidateOperationResult(deleted);
        return deleted;
    }


    public async Task<bool> DeleteSublineaAsync(
        int id)
    {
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
