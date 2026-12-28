namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IPropuestasRepository
{
    Task<List<PropuestaListResponseDto>> GetAllAsync(PropuestaQueryDto query);
    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);
    Task<PropuestaResponseDto?> CreateAsync(int cicloAcademicoId, PropuestaCreateRequestDto request);
    Task<bool> UpdateAsync(int id, PropuestaUpdateRequestDto request);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasDerivedProposalsAsync(int id);
    Task<bool> HasOtherStudentParticipationAsync(int estudianteId, int cicloAcademicoId, int propuestaId);
    Task<bool> ExistsAsync(int id);
    Task<bool?> GetEsPilotoAsync(int id);
}
