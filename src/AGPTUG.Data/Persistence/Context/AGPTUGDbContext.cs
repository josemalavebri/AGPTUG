
namespace AGPTUG.Data.Persistence.Context;
public class AGPTUGDbContext(DbContextOptions<AGPTUGDbContext> options) : DbContext(options)
{

    // USUARIOS Y SEGURIDAD

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<UsuarioRrol> UsuariosRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AGPTUGDbContext).Assembly
        );

        modelBuilder.ApplyGlobalQueryFilters();
    }
}