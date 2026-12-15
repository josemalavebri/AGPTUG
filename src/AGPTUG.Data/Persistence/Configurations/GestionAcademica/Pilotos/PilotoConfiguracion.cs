namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Pilotos;

public class PilotoConfiguracion
    : IEntityTypeConfiguration<Piloto>
{
    public void Configure(EntityTypeBuilder<Piloto> builder)
    {
        builder.ToTable("Pilotos");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.VersionPropuestaId)
            .IsRequired();

        builder.Property(e => e.CicloInicioId)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(e => e.VersionPropuestaId)
            .IsUnique();

        builder.HasIndex(e => e.CicloInicioId);

        builder.HasOne(e => e.VersionPropuesta)
            .WithOne(e => e.Piloto)
            .HasForeignKey<Piloto>(e => e.VersionPropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CicloInicio)
            .WithMany(e => e.Pilotos)
            .HasForeignKey(e => e.CicloInicioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
