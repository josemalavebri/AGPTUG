/* namespace AGPTUG.Infrastructure.Word;

public sealed class WordReaderService : IWordReaderService
{
    public PropuestaResponseDto Leer(Stream documento)
    {
        ValidarDocumento(documento);

        using var word = AbrirDocumento(documento);
        var body = ObtenerCuerpoDocumento(word);
        var datos = ExtraerDatos(body);

        return ConstruirPropuesta(datos);
    }

    private static void ValidarDocumento(Stream documento)
    {
        ArgumentNullException.ThrowIfNull(documento);

        if (!documento.CanRead)
        {
            throw new InfrastructureException(ErrorCode.BadRequest, WordReaderConstants.DocumentoNoLegible);
        }
    }

    private static WordprocessingDocument AbrirDocumento(Stream documento)
    {
        if (documento.CanSeek)
        {
            documento.Position = 0;
        }

        return WordprocessingDocument.Open(documento, false);
    }

    private static Body ObtenerCuerpoDocumento(WordprocessingDocument word) =>
        word.MainDocumentPart?.Document?.Body
        ?? throw new InfrastructureException(ErrorCode.BadRequest, WordReaderConstants.CuerpoNoValido);

    private static Dictionary<string, string> ExtraerDatos(Body body)
    {
        var datos = new Dictionary<string, string>();

        foreach (var control in body.Descendants<SdtElement>())
        {
            var tag = ObtenerTag(control);
            if (!string.IsNullOrWhiteSpace(tag))
            {
                AgregarDato(datos, tag, control.InnerText);
            }
        }

        return datos;
    }

    private static string? ObtenerTag(SdtElement control) =>
        control.SdtProperties?.GetFirstChild<Tag>()?.Val?.Value;

    private static void AgregarDato(Dictionary<string, string> datos, string tag, string valor)
    {
        if (!datos.TryAdd(tag, valor))
        {
            throw new InfrastructureException(
                ErrorCode.BadRequest,
                string.Format(WordReaderConstants.TagDuplicado, tag));
        }
    }

    private static PropuestaResponseDto ConstruirPropuesta(Dictionary<string, string> datos) => new()
    {
        Estudiante1 = ConstruirEstudiante(datos, "Estudiante1"),
        Estudiante2 = ConstruirEstudiante(datos, "Estudiante2"),
        LineaInvestigacion = ObtenerValor(datos, "LineaInvestigacion"),
        SublineaInvestigacion = ObtenerValor(datos, "SublineaInvestigacion"),
        DocenteAuspiciante = ObtenerValor(datos, "DocenteAuspiciante"),
        Tema = ObtenerValor(datos, "Tema"),
        PlanteamientoProblema = ObtenerValor(datos, "PlanteamientoProblema"),
        ObjetivoGeneral = ObtenerValor(datos, "ObjetivoGeneral"),
        ObjetivosEspecificos = ObtenerValor(datos, "ObjetivosEspecificos"),
        AlcanceProyecto = ObtenerValor(datos, "AlcanceProyecto"),
        Incluye = ObtenerValor(datos, "Incluye"),
        NoIncluye = ObtenerValor(datos, "NoIncluye")
    };

    private static EstudianteResponseDto ConstruirEstudiante(Dictionary<string, string> datos, string prefijo) => new()
    {
        Nombre = ObtenerValor(datos, $"{prefijo}.Nombre"),
        Correo = ObtenerValor(datos, $"{prefijo}.Correo"),
        Cedula = ObtenerValor(datos, $"{prefijo}.Cedula"),
        Celular = ObtenerValor(datos, $"{prefijo}.Celular")
    };

    private static string ObtenerValor(Dictionary<string, string> datos, string tag) =>
        datos.GetValueOrDefault(tag, string.Empty);
} */