namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Usuarios;

public class PerfilDocenteConfiguracion : IEntityTypeConfiguration<PerfilDocente>
{
    public void Configure(EntityTypeBuilder<PerfilDocente> builder)
    {
        builder.ToTable("PerfilesDocentes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TituloTercerNivel)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.TituloCuartoNivel)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(x => x.Persona)
            .WithOne(x => x.PerfilDocente)
            .HasForeignKey<PerfilDocente>(x => x.PersonaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TipoTrabajoTitulacion)
            .WithMany()
            .HasForeignKey(x => x.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PersonaId)
            .IsUnique();
    }
}