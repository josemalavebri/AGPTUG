
using AGPTUG.Data.Persistence.Entities.Academico;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Academico;

public class EstadoCicloConfiguracion
    : IEntityTypeConfiguration<EstadoCiclo>
{
    public void Configure(EntityTypeBuilder<EstadoCiclo> builder)
    {
        builder.ToTable("EstadosCiclo");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasMany(e => e.CiclosAcademicos)
            .WithOne(e => e.EstadoCiclo)
            .HasForeignKey(e => e.EstadoCicloId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new EstadoCiclo
            {
                Id = 1,
                Nombre = "Vigente"
            },
            new EstadoCiclo
            {
                Id = 2,
                Nombre = "Cerrado"
            },
            new EstadoCiclo
            {
                Id = 3,
                Nombre = "Planificado"
            }
        );
    }
}
