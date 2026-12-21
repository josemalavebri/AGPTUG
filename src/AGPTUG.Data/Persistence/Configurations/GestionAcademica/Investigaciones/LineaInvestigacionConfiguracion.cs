namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Investigaciones;

public class LineaInvestigacionConfiguracion
    : IEntityTypeConfiguration<LineaInvestigacion>
{
    public void Configure(EntityTypeBuilder<LineaInvestigacion> builder)
    {
        builder.ToTable("LineasInvestigacion");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Descripcion)
            .IsRequired(false);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasMany(e => e.Sublineas)
            .WithOne(e => e.LineaInvestigacion)
            .HasForeignKey(e => e.LineaInvestigacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new LineaInvestigacion
            {
                Id = 1,
                Nombre = "Desarrollo",
                Activo = true
            },
            new LineaInvestigacion
            {
                Id = 2,
                Nombre = "Investigación",
                Activo = true
            }
        );
    }
}