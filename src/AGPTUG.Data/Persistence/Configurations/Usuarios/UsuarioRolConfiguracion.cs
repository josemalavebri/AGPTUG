using AGPTUG.Data.Persistence.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Usuarios;

public class UsuarioRolConfiguracion : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuariosRoles");

        // Clave primaria compuesta
        builder.HasKey(e => new
        {
            e.UsuarioId,
            e.RolId
        });

        // Propiedades
        builder.Property(e => e.UsuarioId)
            .IsRequired();

        builder.Property(e => e.RolId)
            .IsRequired();

        // Índices
        // La PK ya permite búsquedas por UsuarioId.
        builder.HasIndex(e => e.RolId);

        // Relaciones
        builder.HasOne(e => e.Usuario)
            .WithMany(e => e.UsuariosRoles)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Rol)
            .WithMany(e => e.UsuariosRoles)
            .HasForeignKey(e => e.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.FechaAsignacion)
            .IsRequired()
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
