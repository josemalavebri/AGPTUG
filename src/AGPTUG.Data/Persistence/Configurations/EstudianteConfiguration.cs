using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class EstudianteConfiguration : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Cedula)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(e => e.Nombres)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Apellidos)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Telefono)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Activo)
            .IsRequired()
            .HasDefaultValue(true);
    }
}
