using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Business.Services.Implementations;

public class PropuestaService : IPropuestaService
{
    private readonly IPropuestaRepository _propuestaRepository;
    private readonly ICicloAcademicoRepository _cicloRepository;
    private readonly PropuestaBusinessValidator _validator;

    public PropuestaService(
        IPropuestaRepository propuestaRepository,
        ICicloAcademicoRepository cicloRepository,
        PropuestaBusinessValidator validator)
    {
        _propuestaRepository = propuestaRepository;
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync(
        PropuestaQueryDto query)
    {
        return await _propuestaRepository.GetAllAsync(query);
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);

        return propuesta;
    }

    public async Task<PropuestaResponseDto?> CreateAsync(
        PropuestaCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();

        // El validator verificará que exista un ciclo vigente.
        var propuesta = await _propuestaRepository.CreateAsync(
            cicloVigente!.Id,
            request);

        _validator.ValidateCreateResult(propuesta);

        return propuesta;
    }

    public async Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _validator.ValidateExists(propuesta);
        _validator.ValidateUpdate(request);

        var updated = await _propuestaRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _propuestaRepository.ExistsAsync(id);
    }
}
