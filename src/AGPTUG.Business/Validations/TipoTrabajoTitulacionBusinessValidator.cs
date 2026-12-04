using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;

namespace AGPTUG.Business.Validations;

public class TipoTrabajoTitulacionBusinessValidator
{
    public void ValidateExists(
        TipoTrabajoTitulacionDetailResponseDto? tipoTrabajo)
    {
        // Validar que el tipo de trabajo de titulación exista.
    }

    public void ValidateCreate(
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar que el nombre y código sean válidos y únicos.
    }

    public void ValidateUpdate(
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // Validar las restricciones de modificación del catálogo.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar el resultado de la actualización.
    }
}
