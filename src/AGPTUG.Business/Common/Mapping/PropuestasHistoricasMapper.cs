namespace AGPTUG.Business.Mapper;

public static class TesisMapper
{
    public static PropuestaSimilitudDto ToDto(
        PropuestaHistoricaDto propuesta)
    {
        return new PropuestaSimilitudDto
        {
            Id = propuesta.Id.ToString(),
            Nombre = propuesta.Titulo,
            Uri = propuesta.Url ?? string.Empty,
            PorcentajeSimilitud = string.Empty
        };
    }

    public static List<PropuestaSimilitudDto> ToDto(IEnumerable<PropuestaHistoricaDto> propuestas)
    {
        return propuestas
            .Select(ToDto)
            .ToList();
    }
}