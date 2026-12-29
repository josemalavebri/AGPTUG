
namespace AGPTUG.Data.Persistence.Configurations.RevisionAcademica.Revisiones;

public class RevisionConfiguracion
    : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.Property(e => e.Activo).HasDefaultValue(true).IsRequired();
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

        // Una versión puede tener múltiples revisiones.
        builder.HasIndex(e => e.VersionPropuestaId);

        builder.HasIndex(e => e.AsignacionId);

        builder.HasIndex(e => e.EstadoRevisionId);

        builder.HasOne(e => e.VersionPropuesta)
            .WithMany(e => e.Revisiones)
            .HasForeignKey(e => e.VersionPropuestaId)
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
