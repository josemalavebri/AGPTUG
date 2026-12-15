namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.TiposTrabajosTitulacion;

public class TipoTrabajoTitulacionConfiguracion
    : IEntityTypeConfiguration<TipoTrabajoTitulacion>
{
    public void Configure(EntityTypeBuilder<TipoTrabajoTitulacion> builder)
    {
        builder.ToTable("TiposTrabajosTitulacion");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasMany(e => e.Personas)
            .WithOne(e => e.TipoTrabajoTitulacion)
            .HasForeignKey(e => e.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new TipoTrabajoTitulacion
            {
                Id = 1,
                Nombre = "Desarrollo",
                Activo = true
            },
            new TipoTrabajoTitulacion
            {
                Id = 2,
                Nombre = "Investigación",
                Activo = true
            }
        );
    }
}