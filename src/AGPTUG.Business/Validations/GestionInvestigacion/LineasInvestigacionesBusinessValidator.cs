namespace AGPTUG.Business.Validations.GestionInvestigacion;

public class LineasInvestigacionesBusinessValidator : ILineasInvestigacionesBusinessValidator
{
    public void ValidateExists(LineaInvestigacionDetailResponseDto? linea)
    {
        if (linea is null)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró la línea de investigación.");
        }
    }

    public void ValidateSublineaExists(
        SublineaInvestigacionResponseDto? sublinea)
    {
        if (sublinea is null)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró la sublínea de investigación.");
        }
    }

    public void ValidateCreate(LineaInvestigacionCreateRequestDto request)
    {
        ValidateNombre(request.Nombre, "de la línea");
        ValidateDescripcion(request.Descripcion);
    }

    public void ValidateUpdate(LineaInvestigacionUpdateRequestDto request)
    {
        ValidateNombre(request.Nombre, "de la línea");
        ValidateDescripcion(request.Descripcion);
    }

    public void ValidateCreateSublinea(
        SublineaInvestigacionCreateRequestDto request)
    {
        ValidateNombre(request.Nombre, "de la sublínea");
        ValidateDescripcion(request.Descripcion);
        ValidateLineaId(request.LineaInvestigacionId);
    }

    public void ValidateUpdateSublinea(
        SublineaInvestigacionUpdateRequestDto request)
    {
        ValidateNombre(request.Nombre, "de la sublínea");
        ValidateDescripcion(request.Descripcion);
        ValidateLineaId(request.LineaInvestigacionId);
    }

    public void ValidateOperationResult(bool succeeded)
    {
        if (!succeeded)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el registro solicitado.");
        }
    }

    public void ValidateLineaExists(bool exists)
    {
        if (!exists)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró la línea de investigación activa seleccionada.");
        }
    }

    public void ValidateLineaNameIsUnique(bool exists)
    {
        if (exists)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "Ya existe una línea con ese nombre.");
        }
    }

    public void ValidateSublineaNameIsUnique(bool exists)
    {
        if (exists)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "Ya existe una sublínea con ese nombre dentro de la línea seleccionada.");
        }
    }

    public void ValidateCanDeleteLinea(bool hasSublineas)
    {
        if (hasSublineas)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "No se puede desactivar la línea mientras tenga sublíneas asociadas.");
        }
    }

    public void ValidateCanDeleteSublinea(bool hasVersiones)
    {
        if (hasVersiones)
        {
            throw new BusinessException(
                ErrorCode.Conflict,
                "No se puede desactivar la sublínea mientras tenga versiones de propuestas asociadas.");
        }
    }

    private static void ValidateNombre(string? nombre, string etiqueta)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                $"El nombre {etiqueta} es obligatorio.");
        }

        if (nombre.Trim().Length > 150)
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El nombre no puede superar los 150 caracteres.");
        }
    }

    private static void ValidateDescripcion(string? descripcion)
    {
        if (descripcion?.Length > 500)
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "La descripción no puede superar los 500 caracteres.");
        }
    }

    private static void ValidateLineaId(int lineaId)
    {
        if (lineaId <= 0)
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "Debe seleccionar una línea de investigación válida.");
        }
    }
}
