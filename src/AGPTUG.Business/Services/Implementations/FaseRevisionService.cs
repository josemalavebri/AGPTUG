namespace AGPTUG.Business.Services.Implementations;

public class FaseRevisionService : IFaseRevisionService
{
    private readonly IFaseRevisionRepository _faseRevisionRepository;
    private readonly FaseRevisionBusinessValidator _faseRevisionBusinessValidator;

    public FaseRevisionService(
        IFaseRevisionRepository faseRevisionRepository,
        FaseRevisionBusinessValidator faseRevisionBusinessValidator)
    {
        _faseRevisionRepository = faseRevisionRepository;
        _faseRevisionBusinessValidator = faseRevisionBusinessValidator;
    }

    public async Task<List<FaseRevisionListResponseDto>> GetByRevisionIdAsync(
        int revisionId)
    {
        return await _faseRevisionRepository.GetByRevisionIdAsync(revisionId);
    }

    public async Task<FaseRevisionResponseDto> CreateAsync(
        FaseRevisionCreateRequestDto request)
    {
        _faseRevisionBusinessValidator.ValidateCreate(request);

        return await _faseRevisionRepository.CreateAsync(request);
    }
}
