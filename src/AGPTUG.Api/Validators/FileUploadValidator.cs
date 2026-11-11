using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace AGPTUG.Api.Validators;

public sealed class FileUploadValidator
    : AbstractValidator<IFormFile>
{
    private static readonly string[] AllowedExtensions =
    [
        ".pdf",
        ".doc",
        ".docx",
        ".png",
        ".jpg",
        ".jpeg"
    ];

    private const long MaxFileSize = 10 * 1024 * 1024;

    public FileUploadValidator()
    {
        RuleFor(x => x.Length)
            .GreaterThan(0)
            .WithMessage("El archivo no puede estar vacío.");

        RuleFor(x => x.Length)
            .LessThanOrEqualTo(MaxFileSize)
            .WithMessage("El archivo no puede superar los 10 MB.");

        RuleFor(x => x.FileName)
            .Must(HasAllowedExtension)
            .WithMessage("El tipo de archivo no está permitido.");
    }

    private static bool HasAllowedExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName);

        return AllowedExtensions.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase);
    }
}