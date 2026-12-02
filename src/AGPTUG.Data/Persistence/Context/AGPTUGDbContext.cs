using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Persistence.Context;

public class AGPTUGDbContext(DbContextOptions<AGPTUGDbContext> options)
    : DbContext(options)
{
    // USUARIOS Y SEGURIDAD

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<UsuarioRol> UsuariosRoles { get; set; }
    public DbSet<Linea> Lineas { get; set; }

    // ESTUDIANTES Y PROPUESTAS

    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Propuesta> Propuestas { get; set; }

    // ASIGNACIONES Y REVISIONES

    public DbSet<Asignacion> Asignaciones { get; set; }
    public DbSet<EstadoAsignacion> EstadosAsignaciones { get; set; }
    public DbSet<Revision> Revisiones { get; set; }
    public DbSet<Fase> Fases { get; set; }
    public DbSet<FaseRevision> FasesRevisiones { get; set; }
    public DbSet<EstadoRevision> EstadosRevisiones => Set<EstadoRevision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AGPTUGDbContext).Assembly
        );

        modelBuilder.ApplyGlobalQueryFilters();
    }
}
