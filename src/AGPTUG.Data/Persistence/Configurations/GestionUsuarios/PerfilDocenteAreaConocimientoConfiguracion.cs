
namespace AGPTUG.Data.Persistence.Configurations.GestionUsuarios;

public class PerfilDocenteAreaConocimientoConfiguracion
    : IEntityTypeConfiguration<PerfilDocenteAreaConocimiento>
{
    public void Configure(EntityTypeBuilder<PerfilDocenteAreaConocimiento> builder)
    {
        builder.Property(x => x.Activo).HasDefaultValue(true).IsRequired();
        builder.ToTable("PerfilesDocentesAreasConocimiento");

        builder.HasKey(x => new
        {
            x.PerfilDocenteId,
            x.AreaConocimientoId
        });

        builder.HasOne(x => x.PerfilDocente)
            .WithMany(x => x.AreasConocimiento)
            .HasForeignKey(x => x.PerfilDocenteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AreaConocimiento)
            .WithMany(x => x.PerfilesDocentes)
            .HasForeignKey(x => x.AreaConocimientoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
