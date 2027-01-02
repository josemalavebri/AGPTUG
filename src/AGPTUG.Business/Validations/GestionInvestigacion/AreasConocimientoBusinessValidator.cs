namespace AGPTUG.Business.Validations.GestionInvestigacion;

public class AreasConocimientoBusinessValidator : IAreasConocimientoBusinessValidator
{
    public void ValidateExists(AreaConocimientoResponseDto? area)
    {
        if (area is null)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el área de conocimiento.");
        }
    }

    public void ValidateNameIsUnique(bool exists)
    {
        if (exists)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "Ya existe un área de conocimiento con ese nombre.");
        }
    }

    public void ValidateOperationResult(bool succeeded)
    {
        if (!succeeded)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el área de conocimiento.");
        }
    }

}
