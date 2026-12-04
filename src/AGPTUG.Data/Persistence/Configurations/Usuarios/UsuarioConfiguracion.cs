
using AGPTUG.Data.Persistence.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Usuarios;

public class UsuarioConfiguracion
    : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PersonaId)
            .IsRequired();

        builder.Property(e => e.ContrasenaHash)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.UltimoAcceso)
            .HasColumnType("datetime2")
            .IsRequired(false);

        builder.HasIndex(e => e.PersonaId)
            .IsUnique();

        builder.HasOne(e => e.Persona)
            .WithOne(e => e.Usuario)
            .HasForeignKey<Usuario>(e => e.PersonaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
