namespace AGPTUG.Data.PropuestasHistoricas.Context;

public class PropuestasHistoricasDbContextFactory
    : IDesignTimeDbContextFactory<PropuestasHistoricasDbContext>
{
    public PropuestasHistoricasDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PropuestasHistoricasDbContext>();

        optionsBuilder.UseSqlServer(DatabaseConfiguration.ConnectionString);

        return new PropuestasHistoricasDbContext(optionsBuilder.Options);
    }
}
