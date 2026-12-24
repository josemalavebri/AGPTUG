/* using Microsoft.AspNetCore.Http;
using AGPTUG.Models.Storage;

namespace AGPTUG.Web.Common.Mapping.Storages;

public static class FileUploadMapper
{
    public static FileUpload Map(IFormFile file)
    {
        return new FileUpload
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            Length = file.Length,
            OpenReadStream = file.OpenReadStream
        };
    }
} */