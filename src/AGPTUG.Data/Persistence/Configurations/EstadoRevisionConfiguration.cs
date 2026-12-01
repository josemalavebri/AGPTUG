namespace AGPTUG.Data.Persistence.Configurations;

public class EstadoRevisionConfiguration : IEntityTypeConfiguration<EstadoRevision>
{
    public void Configure(EntityTypeBuilder<EstadoRevision> builder)
    {
        builder.ToTable("EstadosRevisiones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new EstadoRevision { Id = 1, Nombre = "Pendiente" },
            new EstadoRevision { Id = 2, Nombre = "En proceso" },
            new EstadoRevision { Id = 3, Nombre = "Con observaciones" },
            new EstadoRevision { Id = 4, Nombre = "Aprobada" },
            new EstadoRevision { Id = 5, Nombre = "Rechazada" }
        );
    }
}
