
using AGPTUG.Data.Persistence.Entities.Academico;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Academico;

public class CicloAcademicoConfiguracion
    : IEntityTypeConfiguration<CicloAcademico>
{
    private const int EstadoVigenteId = 1;

    public void Configure(EntityTypeBuilder<CicloAcademico> builder)
    {
        builder.ToTable("CiclosAcademicos", table =>
        {
            table.HasCheckConstraint(
                "CK_CiclosAcademicos_Fechas",
                "[FechaFin] > [FechaInicio]");

            table.HasCheckConstraint(
                "CK_CiclosAcademicos_Orden",
                "[Orden] > 0");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.FechaInicio)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.FechaFin)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.Orden)
            .IsRequired();

        builder.Property(e => e.EstadoCicloId)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasIndex(e => e.Orden)
            .IsUnique();

        builder.HasIndex(e => e.EstadoCicloId)
            .IsUnique()
            .HasFilter($"[EstadoCicloId] = {EstadoVigenteId}");

        builder.HasOne(e => e.EstadoCiclo)
            .WithMany(e => e.CiclosAcademicos)
            .HasForeignKey(e => e.EstadoCicloId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
