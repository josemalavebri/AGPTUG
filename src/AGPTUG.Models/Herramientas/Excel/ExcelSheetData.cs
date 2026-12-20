namespace AGPTUG.Models.Herramientas.Excel;

public class ExcelSheetData
{
    public string Name { get; set; } = string.Empty;

    public List<string> Headers { get; set; } = [];

    public List<ExcelRow> Rows { get; set; } = [];
}
