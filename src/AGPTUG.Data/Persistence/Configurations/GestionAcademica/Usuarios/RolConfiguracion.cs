namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Usuarios;

public class RolConfiguracion
    : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new Rol
            {
                Id = 1,
                Nombre = "Revisor",
                Activo = true
            },
            new Rol
            {
                Id = 2,
                Nombre = "Coordinador",
                Activo = true
            },
            new Rol
            {
                Id = 3,
                Nombre = "Administrador",
                Activo = true
            },
            new Rol
            {
                Id = 4,
                Nombre = "Dev",
                Activo = true
            }
        );
    }
}
