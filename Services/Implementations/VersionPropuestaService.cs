using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Business.Validations;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Business.Services.Implementations;

public class VersionPropuestaService : IVersionPropuestaService
{
    private readonly IVersionPropuestaRepository _versionRepository;
    private readonly IPropuestaRepository _propuestaRepository;
    private readonly VersionPropuestaBusinessValidator _validator;

    public VersionPropuestaService(
        IVersionPropuestaRepository versionRepository,
        IPropuestaRepository propuestaRepository,
        VersionPropuestaBusinessValidator validator)
    {
        _versionRepository = versionRepository;
        _propuestaRepository = propuestaRepository;
        _validator = validator;
    }

    public async Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(
        int propuestaId)
    {
        var propuestaExists =
            await _propuestaRepository.ExistsAsync(propuestaId);

        _validator.ValidateProposalExists(propuestaExists);

        return await _versionRepository.GetAllByPropuestaAsync(propuestaId);
    }

    public async Task<VersionPropuestaResponseDto?> GetByIdAsync(int id)
    {
        var version = await _versionRepository.GetByIdAsync(id);

        _validator.ValidateExists(version);

        return version;
    }

    public async Task<VersionPropuestaResponseDto?> CreateAsync(
        int propuestaId,
        VersionPropuestaCreateRequestDto request)
    {
        var propuestaExists =
            await _propuestaRepository.ExistsAsync(propuestaId);

        _validator.ValidateProposalExists(propuestaExists);
        _validator.ValidateCreate(request);

        var hasCurrentVersion =
            await _versionRepository.HasCurrentVersionAsync(propuestaId);

        _validator.ValidateHasCurrentVersion(hasCurrentVersion);

        var version = await _versionRepository.CreateAsync(
            propuestaId,
            request);

        _validator.ValidateCreateResult(version);

        return version;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _versionRepository.ExistsAsync(id);
    }

    public async Task<bool> HasCurrentVersionAsync(int propuestaId)
    {
        return await _versionRepository.HasCurrentVersionAsync(propuestaId);
    }
}
