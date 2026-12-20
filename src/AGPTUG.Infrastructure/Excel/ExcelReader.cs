

namespace AGPTUG.Infrastructure.Excel;

public class ExcelReader : IExcelReader
{
    public ExcelReadResult Read(Stream stream)
    {
        using var workbook = new XLWorkbook(stream);

        var result = new ExcelReadResult();

        foreach (var worksheet in workbook.Worksheets)
        {
            var firstRow = worksheet.FirstRowUsed();
            var lastRow = worksheet.LastRowUsed();

            if (firstRow == null || lastRow == null)
                continue;

            var firstColumn = worksheet.FirstColumnUsed()!.ColumnNumber();
            var lastColumn = worksheet.LastColumnUsed()!.ColumnNumber();

            var sheet = new ExcelSheetData
            {
                Name = worksheet.Name
            };

            // Leer encabezados de la primera fila utilizada.
            var headerRow = firstRow.RowNumber();

            for (int col = firstColumn; col <= lastColumn; col++)
            {
                var header = worksheet.Cell(headerRow, col)
                    .GetString()
                    .Trim();

                if (string.IsNullOrWhiteSpace(header))
                    throw new InvalidDataException(
                        $"Encabezado vacío en la columna {col}, hoja {worksheet.Name}.");

                if (sheet.Headers.Contains(
                    header, StringComparer.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException(
                        $"Encabezado duplicado: {header}.");
                }

                sheet.Headers.Add(header);
            }

            // Leer las filas de información.
            for (int row = headerRow + 1;
                 row <= lastRow.RowNumber();
                 row++)
            {
                var excelRow = new ExcelRow
                {
                    RowNumber = row
                };

                bool hasData = false;

                for (int col = firstColumn; col <= lastColumn; col++)
                {
                    var value = worksheet.Cell(row, col)
                        .GetFormattedString();

                    if (!string.IsNullOrWhiteSpace(value))
                        hasData = true;

                    var header = sheet.Headers[col - firstColumn];

                    excelRow.Values[header] =
                        string.IsNullOrWhiteSpace(value) ? null : value;
                }

                if (hasData)
                    sheet.Rows.Add(excelRow);
            }

            result.Sheets.Add(sheet);
        }

        return result;
    }
}
