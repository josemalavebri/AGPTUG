namespace AGPTUG.Business.Validations.GestionAcademica.Pilotos;

public interface IPilotosBusinessValidator
{
    void ValidateExists(PilotoDetailResponseDto? piloto);
    void ValidateCreate(PilotoCreateRequestDto request);
    void ValidateCreateResult(PilotoDetailResponseDto? piloto);
    void ValidateUpdate(PilotoUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
}
