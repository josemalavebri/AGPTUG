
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
    public DbSet<TipoTrabajoTitulacion> TiposTrabajosTitulacion => Set<TipoTrabajoTitulacion>();
    public DbSet<Carrera> Carreras => Set<Carrera>();

    // Gestión de usuarios, perfiles y roles
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
    public DbSet<PerfilDocente> PerfilesDocentes => Set<PerfilDocente>();
    public DbSet<PerfilDocenteAreaConocimiento> PerfilesDocentesAreasConocimiento
        => Set<PerfilDocenteAreaConocimiento>();
    public DbSet<AreaConocimiento> AreasConocimiento => Set<AreaConocimiento>();

    // Gestión de investigación
    public DbSet<LineaInvestigacion> LineasInvestigacion => Set<LineaInvestigacion>();
    public DbSet<SublineaInvestigacion> SublineasInvestigacion => Set<SublineaInvestigacion>();

    // Gestión de estudiantes
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    // Gestión de propuestas
    public DbSet<Propuesta> Propuestas => Set<Propuesta>();
    public DbSet<VersionPropuesta> VersionesPropuestas => Set<VersionPropuesta>();
    public DbSet<ParticipacionPropuesta> ParticipacionesPropuestas => Set<ParticipacionPropuesta>();

    // Gestión de proyectos piloto
    public DbSet<Piloto> Pilotos => Set<Piloto>();

    // Gestión de asignaciones y revisiones
    public DbSet<Asignacion> Asignaciones => Set<Asignacion>();
    public DbSet<EstadoAsignacion> EstadosAsignacion => Set<EstadoAsignacion>();
    public DbSet<Revision> Revisiones => Set<Revision>();
    public DbSet<EstadoRevision> EstadosRevision => Set<EstadoRevision>();
    public DbSet<Observacion> Observaciones => Set<Observacion>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica automáticamente las configuraciones
        // IEntityTypeConfiguration<TEntity>
        // Son Pertenecientes al ensamblado de AGPTUG.Data.Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AGPTUGDbContext).Assembly
        );

        // Aplica automáticamente los filtros globales de consulta
        // Filtro global manual para la propiedad "Activo" de tipo bool
        // Filtra en todas las consultas de entidades que tengan la propiedad "Activo" de tipo bool.
        // Si es activo = true, se incluye en la consulta, de lo contrario se excluye.
        modelBuilder.ApplyGlobalQueryFilters();

    }
}
