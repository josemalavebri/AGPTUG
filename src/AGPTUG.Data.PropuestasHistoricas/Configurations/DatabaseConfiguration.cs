namespace AGPTUG.Data.PropuestasHistoricas.Configurations;

public static class DatabaseConfiguration
{
    public const string ConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;" +
        "Database=AGPTUG_Propuestas;" +
        "Trusted_Connection=True;" +
        "TrustServerCertificate=True;";
}
