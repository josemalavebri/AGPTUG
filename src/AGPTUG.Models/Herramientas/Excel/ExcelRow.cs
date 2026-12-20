namespace AGPTUG.Models.Herramientas.Excel;

public class ExcelRow
{
    public int RowNumber { get; set; }

    public Dictionary<string, string?> Values { get; set; }
        = new(StringComparer.OrdinalIgnoreCase);
}
