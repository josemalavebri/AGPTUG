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
    }
}
