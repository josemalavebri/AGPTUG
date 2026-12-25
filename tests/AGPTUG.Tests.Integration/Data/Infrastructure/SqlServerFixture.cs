using AGPTUG.Data.Persistence.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AGPTUG.Data.PropuestasHistoricas.Context;

namespace AGPTUG.Tests.Integration.Data.Infrastructure;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly string _databaseName = $"AGPTUG_Tests_{Guid.NewGuid():N}";
    private string _connectionString = string.Empty;

    public AGPTUGDbContext CrearContexto() => new(new DbContextOptionsBuilder<AGPTUGDbContext>()
        .UseSqlServer(_connectionString).Options);

    public PropuestasHistoricasDbContext CrearContextoHistorico()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString) { InitialCatalog = _databaseName + "_Historicas" };
        return new(new DbContextOptionsBuilder<PropuestasHistoricasDbContext>().UseSqlServer(builder.ConnectionString).Options);
    }

    public async Task InitializeAsync()
    {
        var source = Environment.GetEnvironmentVariable("AGPTUG_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(source) && !OperatingSystem.IsWindows())
            throw new InvalidOperationException("Configura AGPTUG_TEST_CONNECTION_STRING con un servidor SQL Server de pruebas.");

        var builder = new SqlConnectionStringBuilder(source ??
            "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        {
            InitialCatalog = _databaseName,
            AttachDBFilename = string.Empty
        };
        _connectionString = builder.ConnectionString;
        await using var context = CrearContexto();
        try
        {
            await context.Database.MigrateAsync();
            await using var historicas = CrearContextoHistorico();
            await historicas.Database.MigrateAsync();
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    public async Task DisposeAsync()
    {
        if (string.IsNullOrEmpty(_connectionString)) return;
        var builder = new SqlConnectionStringBuilder(_connectionString);
        if (builder.InitialCatalog != _databaseName || !_databaseName.StartsWith("AGPTUG_Tests_", StringComparison.Ordinal))
            throw new InvalidOperationException("La limpieza solo admite la base temporal creada por esta fixture.");
        await using var context = CrearContexto();
        await context.Database.EnsureDeletedAsync();
        await using var historicas = CrearContextoHistorico();
        await historicas.Database.EnsureDeletedAsync();
    }
}

[CollectionDefinition("SqlServer")]
public sealed class SqlServerCollection : ICollectionFixture<SqlServerFixture> { }
