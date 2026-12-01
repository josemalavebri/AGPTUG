using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class FaseConfiguration : IEntityTypeConfiguration<Fase>
{
    public void Configure(EntityTypeBuilder<Fase> builder)
    {
        builder.ToTable("Fases");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasData(
            new Fase
            {
                Id = 1,
                Nombre = "Título"
            },
            new Fase
            {
                Id = 2,
                Nombre = "Objetivo general"
            },
            new Fase
            {
                Id = 3,
                Nombre = "Objetivos específicos"
            },
            new Fase
            {
                Id = 4,
                Nombre = "Alcance"
            }
        );
    }
}
