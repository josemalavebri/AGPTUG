using AGPTUG.Models.PropuestaHistorica.Response;
using AGPTUG.Models.Tesis.Response;

namespace AGPTUG.Business.Tesis;

public static class TesisMapper
{
    public static TesisDTORes ToDto(
        PropuestaHistoricaDto propuesta)
    {
        return new TesisDTORes
        {
            Id = propuesta.Id.ToString(),
            Nombre = propuesta.Titulo,
            Uri = propuesta.Url ?? string.Empty,
            PorcentajeSimilitud = string.Empty
        };
    }

    public static List<TesisDTORes> ToDto(
        IEnumerable<PropuestaHistoricaDto> propuestas)
    {
        return propuestas
            .Select(ToDto)
            .ToList();
    }
}