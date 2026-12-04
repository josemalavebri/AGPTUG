
using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Revisiones;

public class AsignacionConfiguracion
    : IEntityTypeConfiguration<Asignacion>
{
    public void Configure(EntityTypeBuilder<Asignacion> builder)
    {
        builder.ToTable("Asignaciones", table =>
        {
            table.HasCheckConstraint(
                "CK_Asignaciones_Fechas",
                "[FechaFinalizacion] IS NULL OR [FechaFinalizacion] >= [FechaAsignacion]");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PropuestaId)
            .IsRequired();

        builder.Property(e => e.UsuarioId)
            .IsRequired();

        builder.Property(e => e.EstadoAsignacionId)
            .IsRequired();

        builder.Property(e => e.FechaAsignacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.FechaFinalizacion)
            .HasColumnType("datetime2")
            .IsRequired(false);

        // Una propuesta puede tener varias asignaciones históricas.
        builder.HasIndex(e => e.PropuestaId);

        builder.HasIndex(e => e.UsuarioId);

        builder.HasIndex(e => e.EstadoAsignacionId);

        builder.HasOne(e => e.Propuesta)
            .WithMany(e => e.Asignaciones)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Usuario)
            .WithMany(e => e.Asignaciones)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.EstadoAsignacion)
            .WithMany(e => e.Asignaciones)
            .HasForeignKey(e => e.EstadoAsignacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
