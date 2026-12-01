using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nombres)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Apellidos)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Cedula)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(u => u.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Telefono)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.ContrasenaHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.FechaCreacion)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(u => u.Cedula)
            .IsUnique();

        builder.HasIndex(u => u.Correo)
            .IsUnique();

        builder.HasOne(u => u.Linea)
            .WithMany(l => l.Usuarios)
            .HasForeignKey(u => u.LineaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
