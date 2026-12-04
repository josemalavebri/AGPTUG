
using AGPTUG.Data.Persistence.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Usuarios;

public class UsuarioRolConfiguracion
    : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuariosRoles", table =>
        {
            table.HasCheckConstraint(
                "CK_UsuariosRoles_Fechas",
                "[FechaDesactivacion] IS NULL OR [FechaDesactivacion] >= [FechaAsignacion]");
        });

        builder.HasKey(e => new
        {
            e.UsuarioId,
            e.RolId
        });

        builder.Property(e => e.UsuarioId)
            .IsRequired();

        builder.Property(e => e.RolId)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(e => e.FechaAsignacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.FechaDesactivacion)
            .HasColumnType("datetime2")
            .IsRequired(false);

        builder.HasIndex(e => e.RolId);

        builder.HasOne(e => e.Usuario)
            .WithMany(e => e.UsuariosRoles)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Rol)
            .WithMany(e => e.UsuariosRoles)
            .HasForeignKey(e => e.RolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
