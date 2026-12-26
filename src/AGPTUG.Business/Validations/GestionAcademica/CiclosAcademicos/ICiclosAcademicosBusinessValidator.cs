namespace AGPTUG.Business.Validations.GestionAcademica.CiclosAcademicos;

public interface ICiclosAcademicosBusinessValidator
{
    void ValidateExists(CicloAcademicoDetailResponseDto? ciclo);
    void ValidateVigente(CicloAcademicoDetailResponseDto? ciclo);
    void ValidateCreate(CicloAcademicoCreateRequestDto request);
    void ValidateUpdate(CicloAcademicoUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
}
