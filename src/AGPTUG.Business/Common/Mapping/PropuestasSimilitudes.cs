namespace AGPTUG.Business.Common.Mapping;

public static class PropuestasSimilitudesMapper
{
    public static void AsignarSimilitudes(
        List<PropuestaSimilitudDto> tesis,
        List<SimilitudBatchRes> similitudes)
    {
        foreach (var resultado in similitudes)
        {
            if (resultado.Indice < 0 ||
                resultado.Indice >= tesis.Count)
            {
                continue;
            }

            tesis[resultado.Indice].PorcentajeSimilitud =
                $"{resultado.Similitud.ToString(
                    "F2",
                    CultureInfo.InvariantCulture)}%";
        }
    }
}