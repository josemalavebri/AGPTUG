using AGPTUG.Data.Persistence.Entities.Estudiantes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Estudiantes;

public class EstudianteConfiguracion
    : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");

        // Clave primaria
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Cedula)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.Nombres)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Apellidos)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Correo)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Telefono)
            .HasMaxLength(15)
            .IsRequired(false);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        // Índices
        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        // Relaciones
        builder.HasMany(e => e.Participaciones)
            .WithOne(e => e.Estudiante)
            .HasForeignKey(e => e.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
