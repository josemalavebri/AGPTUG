namespace AGPTUG.Shared.Helpers;

public static class FileHelper
{
    public static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",

            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",

            ".txt" => "text/plain",

            ".doc" => "application/msword",
            ".docx" =>
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",

            ".xls" =>
                "application/vnd.ms-excel",
            ".xlsx" =>
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

            ".zip" => "application/zip",

            _ => "application/octet-stream"
        };
    }
}