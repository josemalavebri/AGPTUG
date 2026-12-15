namespace AGPTUG.Data.PropuestasHistoricas.Configurations;

public class PropuestaConfiguration : IEntityTypeConfiguration<PropuestaHistorica>
{
    public void Configure(EntityTypeBuilder<PropuestaHistorica> builder)
    {
        builder.ToTable("Propuestas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Carrera).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Numero).HasColumnType("nvarchar(max)");
        builder.Property(p => p.CodigoInventario).HasColumnType("nvarchar(max)");
        builder.Property(p => p.FechaIngresoBiblioteca).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Ejemplares).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Titulo).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Autores).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Tutor).HasColumnType("nvarchar(max)");
        builder.Property(p => p.AnioPublicacion).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Cd).HasColumnType("nvarchar(max)");
        builder.Property(p => p.EstadoRepositorio).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Url).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Estudiantes).HasColumnType("nvarchar(max)");
        builder.Property(p => p.Estado).HasColumnType("nvarchar(max)");
    }
}
