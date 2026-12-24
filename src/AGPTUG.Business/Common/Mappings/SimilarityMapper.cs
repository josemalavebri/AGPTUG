namespace AGPTUG.Business.Common.Mappings;

public static class SimilarityMapper
{
    public static void AsignarSimilitudes(
        List<PropuestaSimilitudResponseDto> propuestas,
        List<SimilitudBatch> similitudes)
    {
        foreach (var resultado in similitudes)
        {
            if (resultado.Indice < 0 ||
                resultado.Indice >= propuestas.Count)
            {
                continue;
            }

            propuestas[resultado.Indice].PorcentajeSimilitud =
                $"{resultado.Similitud.ToString(
                    "F2",
                    CultureInfo.InvariantCulture)}%";
        }
    }
}