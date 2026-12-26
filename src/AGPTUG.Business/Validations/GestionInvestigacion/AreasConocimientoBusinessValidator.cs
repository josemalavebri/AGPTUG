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

    public void ValidateCreate(AreaConocimientoCreateRequestDto request)
    {
        ValidateNombre(request.Nombre);
    }

    public void ValidateUpdate(AreaConocimientoUpdateRequestDto request)
    {
        ValidateNombre(request.Nombre);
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

    public void ValidateCanDeactivate(bool hasPerfilesDocentes)
    {
        if (hasPerfilesDocentes)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "No se puede desactivar el área mientras esté asociada a perfiles docentes.");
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

    private static void ValidateNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El nombre del área es obligatorio.");
        }

        if (nombre.Trim().Length > 150)
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El nombre del área no puede superar los 150 caracteres.");
        }
    }
}
