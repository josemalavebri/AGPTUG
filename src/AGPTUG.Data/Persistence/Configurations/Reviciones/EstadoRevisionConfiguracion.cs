using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Revisiones;

public class EstadoRevisionConfiguracion
    : IEntityTypeConfiguration<EstadoRevision>
{
    public void Configure(EntityTypeBuilder<EstadoRevision> builder)
    {
        builder.ToTable("EstadosRevisiones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.EsFinal)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new EstadoRevision
            {
                Id = 1,
                Nombre = "Pendiente",
                EsFinal = false
            },
            new EstadoRevision
            {
                Id = 2,
                Nombre = "En proceso",
                EsFinal = false
            },
            new EstadoRevision
            {
                Id = 3,
                Nombre = "Cambio",
                EsFinal = false
            },
            new EstadoRevision
            {
                Id = 4,
                Nombre = "Pendiente del envío del estudiante",
                EsFinal = false
            },
            new EstadoRevision
            {
                Id = 5,
                Nombre = "Aprobado sin observaciones",
                EsFinal = true
            },
            new EstadoRevision
            {
                Id = 6,
                Nombre = "Aprobado con observaciones",
                EsFinal = true
            },
            new EstadoRevision
            {
                Id = 7,
                Nombre = "Rechazado",
                EsFinal = true
            }
        );
    }
}
