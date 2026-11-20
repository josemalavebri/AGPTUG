namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuariosRoles");

        builder.HasKey(ur => new
        {
            ur.UsuarioId,
            ur.RolId
        });

        builder.HasData(
            new UsuarioRol
            {
                UsuarioId = 1,
                RolId = 3
            },
            new UsuarioRol
            {
                UsuarioId = 2,
                RolId = 1
            },
            new UsuarioRol
            {
                UsuarioId = 3,
                RolId = 2
            }
        );
    }
}
