using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Revisiones;

public class AsignacionConfiguracion
    : IEntityTypeConfiguration<Asignacion>
{
    public void Configure(EntityTypeBuilder<Asignacion> builder)
    {
        builder.ToTable("Asignaciones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PropuestaId)
            .IsRequired();

        builder.Property(e => e.UsuarioId)
            .IsRequired();

        builder.Property(e => e.EstadoAsignacionId)
            .IsRequired();

        builder.Property(e => e.Fecha)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(e => e.PropuestaId)
            .IsUnique();

        builder.HasIndex(e => e.UsuarioId);

        builder.HasIndex(e => e.EstadoAsignacionId);

        builder.HasOne(e => e.Propuesta)
            .WithOne(e => e.Asignacion)
            .HasForeignKey<Asignacion>(e => e.PropuestaId)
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
