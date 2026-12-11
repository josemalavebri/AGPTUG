
namespace AGPTUG.Propuestas.Configurations;

public class PropuestasHistoricasConfiguration : IEntityTypeConfiguration<PropuestaHistorica>
{
    public void Configure(EntityTypeBuilder<PropuestaHistorica> builder)
    {
        builder.ToTable("Propuestas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Carrera)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.Numero);

        builder.Property(p => p.CodigoInventario)
            .HasMaxLength(250);

        builder.Property(p => p.FechaIngresoBiblioteca)
            .HasColumnType("datetime2");

        builder.Property(p => p.Ejemplares)
            .HasMaxLength(100);

        builder.Property(p => p.Titulo)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(p => p.Autores)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Tutor)
            .HasMaxLength(500);

        builder.Property(p => p.AnioPublicacion);

        builder.Property(p => p.Cd);

        builder.Property(p => p.EstadoRepositorio)
            .HasMaxLength(500);

        builder.Property(p => p.Url)
            .HasMaxLength(2048);

        builder.Property(p => p.Estudiantes)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Estado)
            .HasMaxLength(250);
    }
}
