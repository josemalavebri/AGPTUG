namespace AGPTUG.Data.PropuestasHistoricas.Context;

public class PropuestasHistoricasDbContext : DbContext
{
    public PropuestasHistoricasDbContext(DbContextOptions<PropuestasHistoricasDbContext> options) : base(options)
    {
    }

    public DbSet<PropuestaHistorica> PropuestasHistoricas => Set<PropuestaHistorica>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PropuestasHistoricasDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
