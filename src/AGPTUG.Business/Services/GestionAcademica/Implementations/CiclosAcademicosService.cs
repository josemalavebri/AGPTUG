namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class CiclosAcademicosService : ICiclosAcademicosService
{
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly CiclosAcademicosBusinessValidator _validator;

    public CiclosAcademicosService(
        ICiclosAcademicosRepository cicloRepository,
        CiclosAcademicosBusinessValidator validator)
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
        var ciclo = (await _cicloRepository.GetByIdAsync(id)).FirstOrDefault();

        _validator.ValidateExists(ciclo);

        return ciclo;
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync()
    {
        var ciclo = (await _cicloRepository.GetVigenteAsync()).FirstOrDefault();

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
        var ciclo = (await _cicloRepository.GetByIdAsync(id)).FirstOrDefault();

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

    public async Task<bool> DeleteAsync(int id)
    {
        return await _cicloRepository.DeleteAsync(id);
    }
}
