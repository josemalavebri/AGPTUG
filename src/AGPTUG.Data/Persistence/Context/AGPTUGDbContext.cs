
namespace AGPTUG.Data.Persistence.Context;

public class AGPTUGDbContext : DbContext
{
    public AGPTUGDbContext(
        DbContextOptions<AGPTUGDbContext> options)
        : base(options)
    {
    }

    // Gestión académica
    public DbSet<CicloAcademico> CiclosAcademicos => Set<CicloAcademico>();
    public DbSet<EstadoCiclo> EstadosCiclo => Set<EstadoCiclo>();

    // Usuarios y permisos
    public DbSet<Persona> Personas => Set<Persona>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
    public DbSet<TipoTrabajoTitulacion> TiposTrabajosTitulacion => Set<TipoTrabajoTitulacion>();

    // Investigación
    public DbSet<LineaInvestigacion> LineasInvestigacion => Set<LineaInvestigacion>();
    public DbSet<SublineaInvestigacion> SublineasInvestigacion => Set<SublineaInvestigacion>();

    // Estudiantes
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    // Propuestas y versiones
    public DbSet<Propuesta> Propuestas => Set<Propuesta>();
    public DbSet<ParticipacionPropuesta> ParticipacionesPropuestas => Set<ParticipacionPropuesta>();
    public DbSet<VersionPropuesta> VersionesPropuestas => Set<VersionPropuesta>();

    // Pilotos
    public DbSet<Piloto> Pilotos => Set<Piloto>();

    // Asignaciones y revisiones
    public DbSet<EstadoAsignacion> EstadosAsignacion => Set<EstadoAsignacion>();
    public DbSet<Asignacion> Asignaciones => Set<Asignacion>();
    public DbSet<EstadoRevision> EstadosRevision => Set<EstadoRevision>();
    public DbSet<Revision> Revisiones => Set<Revision>();
    public DbSet<Observacion> Observaciones => Set<Observacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar automáticamente las configuraciones
        // IEntityTypeConfiguration<TEntity>
        // pertenecientes al ensamblado de AGPTUG.Data.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AGPTUGDbContext).Assembly
        );
        modelBuilder.ApplyGlobalQueryFilters();

    }
}
