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
        ValidateDescripcion(request.Descripcion);
    }

    public void ValidateUpdate(AreaConocimientoUpdateRequestDto request)
    {
        ValidateNombre(request.Nombre);
        ValidateDescripcion(request.Descripcion);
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

    private static void ValidateDescripcion(string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "La descripción del área es obligatoria.");
        }

        if (descripcion.Trim().Length > 500)
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "La descripción del área no puede superar los 500 caracteres.");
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
