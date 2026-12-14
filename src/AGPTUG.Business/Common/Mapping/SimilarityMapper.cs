namespace AGPTUG.Business.Common.Mapping;

public static class SimilarityMapper
{
    public static void AsignarSimilitudes(
        List<PropuestaSimilitudDto> propuestas,
        List<SimilitudBatchRes> similitudes)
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