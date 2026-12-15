namespace AGPTUG.Data.Persistence.Configurations.RevisionAcademica.Revisiones;

public class ObservacionConfiguracion
    : IEntityTypeConfiguration<Observacion>
{
    public void Configure(EntityTypeBuilder<Observacion> builder)
    {
        builder.ToTable("Observaciones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.RevisionId)
            .IsRequired();

        builder.Property(e => e.Contenido)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(e => e.FechaObservacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(e => e.RevisionId);

        builder.HasOne(e => e.Revision)
            .WithMany(e => e.Observaciones)
            .HasForeignKey(e => e.RevisionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
