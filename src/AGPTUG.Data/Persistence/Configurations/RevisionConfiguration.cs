namespace AGPTUG.Data.Persistence.Configurations;

public class RevisionConfiguration : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.ToTable("Revisiones");

        builder.HasKey(r => r.AsignacionId);

        builder.Property(r => r.Observacion)
            .HasMaxLength(500);

        builder.HasOne(r => r.EstadoRevision)
            .WithMany()
            .HasForeignKey(r => r.EstadoRevisionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}