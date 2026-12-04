using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Investigacion.Request;
using AGPTUG.Models.Investigacion.Response;

namespace AGPTUG.Business.Services.Implementations;

public class LineaInvestigacionService : ILineaInvestigacionService
{
    private readonly ILineaInvestigacionRepository _lineaRepository;
    private readonly LineaInvestigacionBusinessValidator _validator;

    public LineaInvestigacionService(
        ILineaInvestigacionRepository lineaRepository,
        LineaInvestigacionBusinessValidator validator)
    {
        _lineaRepository = lineaRepository;
        _validator = validator;
    }

    public async Task<List<LineaInvestigacionListResponseDto>> GetAllAsync()
    {
        return await _lineaRepository.GetAllAsync();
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

        return await _lineaRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);

        _validator.ValidateExists(linea);
        _validator.ValidateUpdate(request);

        var updated = await _lineaRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<SublineaInvestigacionResponseDto?> CreateSublineaAsync(
        SublineaInvestigacionCreateRequestDto request)
    {
        _validator.ValidateCreateSublinea(request);

        return await _lineaRepository.CreateSublineaAsync(request);
    }

    public async Task<bool> UpdateSublineaAsync(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        var sublinea = await _lineaRepository.GetSublineaByIdAsync(id);

        _validator.ValidateSublineaExists(sublinea);
        _validator.ValidateUpdateSublinea(request);

        var updated =
            await _lineaRepository.UpdateSublineaAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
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
