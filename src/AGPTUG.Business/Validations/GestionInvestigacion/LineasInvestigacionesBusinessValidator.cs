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

}
