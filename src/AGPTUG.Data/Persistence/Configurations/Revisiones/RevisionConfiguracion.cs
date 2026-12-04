
using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Revisiones;

public class RevisionConfiguracion
    : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.ToTable("Revisiones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.VersionPropuestaId)
            .IsRequired();

        builder.Property(e => e.AsignacionId)
            .IsRequired();

        builder.Property(e => e.EstadoRevisionId)
            .IsRequired();

        builder.Property(e => e.FechaRevision)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(e => e.VersionPropuestaId)
            .IsUnique();

        builder.HasIndex(e => e.AsignacionId);

        builder.HasIndex(e => e.EstadoRevisionId);

        builder.HasOne(e => e.VersionPropuesta)
            .WithOne(e => e.Revision)
            .HasForeignKey<Revision>(e => e.VersionPropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Asignacion)
            .WithMany(e => e.Revisiones)
            .HasForeignKey(e => e.AsignacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.EstadoRevision)
            .WithMany(e => e.Revisiones)
            .HasForeignKey(e => e.EstadoRevisionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
