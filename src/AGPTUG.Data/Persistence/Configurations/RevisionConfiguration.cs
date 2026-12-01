namespace AGPTUG.Data.Persistence.Configurations;

public class RevisionConfiguration : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.ToTable("Revisiones");

        builder.HasKey(r => r.AsignacionId);

        builder.Property(r => r.EstadoRevisionId)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(r => r.Observacion)
            .IsRequired(false);

        builder.HasOne(r => r.Asignacion)
            .WithOne(a => a.Revision)
            .HasForeignKey<Revision>(r => r.AsignacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.EstadoRevision)
            .WithMany(e => e.Revisiones)
            .HasForeignKey(r => r.EstadoRevisionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
