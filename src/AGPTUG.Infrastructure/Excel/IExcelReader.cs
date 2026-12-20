namespace AGPTUG.Infrastructure.Excel.Interfaces;

public interface IExcelReader
{
    ExcelReadResult Read(Stream stream);
}
