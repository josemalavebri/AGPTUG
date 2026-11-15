
using AGPTUG.Data.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AGPTUG.Data.Persistence.Factories;

public class AGPTUGDbContextFactory
    : IDesignTimeDbContextFactory<AGPTUGDbContext>
{
    public AGPTUGDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();

        var webPath = FindWebProjectDirectory(currentDirectory);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(webPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile(
                $"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json",
                optional: true
            )
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No se encontró DefaultConnection."
            );
        }

        var options = new DbContextOptionsBuilder<AGPTUGDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AGPTUGDbContext(options);
    }

    private static string FindWebProjectDirectory(string directory)
    {
        var current = new DirectoryInfo(directory);

        while (current != null)
        {
            var webPath = Path.Combine(
                current.FullName,
                "src",
                "AGPTUG.Web"
            );

            if (File.Exists(Path.Combine(webPath, "appsettings.json")))
                return webPath;

            current = current.Parent;
        }

        throw new DirectoryNotFoundException(
            "No se encontró el directorio de AGPTUG.Web."
        );
    }
}
