namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public interface IPropuestaBusinessValidator
{
    void ValidateExists(PropuestaDetailResponseDto? propuesta);
    void ValidateCreate(PropuestaCreateRequestDto request);
    void ValidateCreateResult(PropuestaResponseDto? propuesta);
    void ValidateUpdate(PropuestaUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
}
