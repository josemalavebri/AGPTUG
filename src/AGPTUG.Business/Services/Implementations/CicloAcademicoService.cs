using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.CiclosAcademicos.Request;
using AGPTUG.Models.CiclosAcademicos.Response;

namespace AGPTUG.Business.Services.Implementations;

public class CicloAcademicoService : ICicloAcademicoService
{
    private readonly ICicloAcademicoRepository _cicloRepository;
    private readonly CicloAcademicoBusinessValidator _validator;

    public CicloAcademicoService(
        ICicloAcademicoRepository cicloRepository,
        CicloAcademicoBusinessValidator validator)
    {
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<CicloAcademicoListResponseDto>> GetAllAsync(
        CicloAcademicoQueryDto query)
    {
        return await _cicloRepository.GetAllAsync(query);
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetByIdAsync(int id)
    {
        var ciclo = await _cicloRepository.GetByIdAsync(id);

        _validator.ValidateExists(ciclo);

        return ciclo;
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync()
    {
        var ciclo = await _cicloRepository.GetVigenteAsync();

        _validator.ValidateVigente(ciclo);

        return ciclo;
    }

    public async Task<List<EstadoCicloResponseDto>> GetEstadosAsync()
    {
        return await _cicloRepository.GetEstadosAsync();
    }

    public async Task CreateAsync(CicloAcademicoCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        await _cicloRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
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
}
