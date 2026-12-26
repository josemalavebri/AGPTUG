namespace AGPTUG.Business.Validations.GestionInvestigacion;

public interface ILineasInvestigacionesBusinessValidator
{
    void ValidateExists(LineaInvestigacionDetailResponseDto? linea);
    void ValidateSublineaExists( SublineaInvestigacionResponseDto? sublinea);
    void ValidateCreate(LineaInvestigacionCreateRequestDto request);
    void ValidateUpdate(LineaInvestigacionUpdateRequestDto request);
    void ValidateCreateSublinea( SublineaInvestigacionCreateRequestDto request);
    void ValidateUpdateSublinea( SublineaInvestigacionUpdateRequestDto request);
    void ValidateOperationResult(bool succeeded);
    void ValidateLineaExists(bool exists);
    void ValidateLineaNameIsUnique(bool exists);
    void ValidateSublineaNameIsUnique(bool exists);
    void ValidateCanDeleteLinea(bool hasSublineas);
    void ValidateCanDeleteSublinea(bool hasVersiones);
}
