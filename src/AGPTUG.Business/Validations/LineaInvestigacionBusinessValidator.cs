using AGPTUG.Models.Investigacion.Request;
using AGPTUG.Models.Investigacion.Response;

namespace AGPTUG.Business.Validations;

public class LineaInvestigacionBusinessValidator
{
    public void ValidateExists(LineaInvestigacionDetailResponseDto? linea)
    {
        // Validar que la línea de investigación exista.
    }

    public void ValidateSublineaExists(
        SublineaInvestigacionResponseDto? sublinea)
    {
        // Validar que la sublínea exista.
    }

    public void ValidateCreate(LineaInvestigacionCreateRequestDto request)
    {
        // Validar los datos de creación.
    }

    public void ValidateUpdate(LineaInvestigacionUpdateRequestDto request)
    {
        // Validar los datos de actualización.
    }

    public void ValidateCreateSublinea(
        SublineaInvestigacionCreateRequestDto request)
    {
        // Validar los datos de creación de la sublínea.
        // Validar la línea de investigación asociada.
    }

    public void ValidateUpdateSublinea(
        SublineaInvestigacionUpdateRequestDto request)
    {
        // Validar los datos de actualización de la sublínea.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar el resultado de la actualización.
    }
}
