namespace AGPTUG.Infrastructure.Excel;

public interface IExcelReader
{
    ExcelReadResult Read(Stream stream);
}
