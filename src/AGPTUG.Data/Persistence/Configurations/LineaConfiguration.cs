namespace AGPTUG.Data.Persistence.Configurations;

public class LineaConfiguration : IEntityTypeConfiguration<Linea>
{
    public void Configure(EntityTypeBuilder<Linea> builder)
    {
        builder.ToTable("Lineas");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasData(
            new Linea
            {
                Id = 1,
                Nombre = "Desarrollo"
            },
            new Linea
            {
                Id = 2,
                Nombre = "Investigación"
            }

        );
    }
}
