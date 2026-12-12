
using ClosedXML.Excel;

namespace AGPTUG.Data.Propuestas.Import;

public class PropuestasExcelImporter
{
    private readonly PropuestasHistoricasDbContext _context;

    public PropuestasExcelImporter(PropuestasHistoricasDbContext context)
    {
        _context = context;
    }

    public async Task<int> ImportAsync(string filePath)
    {
        var propuestas = Read(filePath);

        if (propuestas.Count == 0)
            return 0;

        await _context.PropuestasHistoricas.AddRangeAsync(propuestas);

        await _context.SaveChangesAsync();

        return propuestas.Count;
    }

    public IReadOnlyCollection<PropuestaHistorica> Read(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("No se encontró el archivo Excel.", filePath);

        using var workbook = new XLWorkbook(filePath);

        var worksheet = workbook.Worksheet(1);
        var firstRow = worksheet.FirstRowUsed();
        var lastRow = worksheet.LastRowUsed();

        if (firstRow is null || lastRow is null ||
            firstRow.RowNumber() == lastRow.RowNumber())
            return [];

        var propuestas = new List<PropuestaHistorica>();

        for (var row = firstRow.RowNumber() + 1;
             row <= lastRow.RowNumber();
             row++)
        {
            var propuesta = new PropuestaHistorica
            {
                Carrera = GetCellValue(worksheet, row, 1),
                Numero = GetCellValue(worksheet, row, 2),
                CodigoInventario = GetCellValue(worksheet, row, 3),
                FechaIngresoBiblioteca = GetCellValue(worksheet, row, 4),
                Ejemplares = GetCellValue(worksheet, row, 5),
                Titulo = GetCellValue(worksheet, row, 6),
                Autores = GetCellValue(worksheet, row, 7),
                Tutor = GetCellValue(worksheet, row, 8),
                AnioPublicacion = GetCellValue(worksheet, row, 9),
                Cd = GetCellValue(worksheet, row, 10),
                EstadoRepositorio = GetCellValue(worksheet, row, 11),
                Url = GetCellValue(worksheet, row, 12),
                Estudiantes = GetCellValue(worksheet, row, 13),
                Estado = GetCellValue(worksheet, row, 14)
            };

            if (!IsEmpty(propuesta))
                propuestas.Add(propuesta);
        }

        return propuestas;
    }

    private static string? GetCellValue(
        IXLWorksheet worksheet, int row, int column)
    {
        var value = worksheet.Cell(row, column).GetFormattedString();

        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static bool IsEmpty(PropuestaHistorica propuesta)
    {
        return propuesta.Carrera is null
            && propuesta.Numero is null
            && propuesta.CodigoInventario is null
            && propuesta.FechaIngresoBiblioteca is null
            && propuesta.Ejemplares is null
            && propuesta.Titulo is null
            && propuesta.Autores is null
            && propuesta.Tutor is null
            && propuesta.AnioPublicacion is null
            && propuesta.Cd is null
            && propuesta.EstadoRepositorio is null
            && propuesta.Url is null
            && propuesta.Estudiantes is null
            && propuesta.Estado is null;
    }
}
