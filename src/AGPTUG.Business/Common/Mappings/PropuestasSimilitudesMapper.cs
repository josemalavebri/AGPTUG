namespace AGPTUG.Business.Common.Mapping;

public static class PropuestasSimilitudesMapper
{
    public static PropuestaSimilitudResponseDto ToDto(
        PropuestaHistoricaDto propuesta)
    {
        return new PropuestaSimilitudResponseDto
        {
            Id = propuesta.Id.ToString(),
            Nombre = propuesta.Titulo,
            Uri = propuesta.Url ?? string.Empty,
            PorcentajeSimilitud = string.Empty
        };
    }

    public static List<PropuestaSimilitudResponseDto> ToDto(IEnumerable<PropuestaHistoricaDto> propuestas)
    {
        return propuestas
            .Select(ToDto)
            .ToList();
    }
}