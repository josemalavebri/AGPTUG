using System.Globalization;
using AGPTUG.Models.Tesis.Response;

namespace AGPTUG.Business.Tesis;

public static class TesisSimilarityMapper
{
    public static void AsignarSimilitudes(
        List<TesisDTORes> tesis,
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