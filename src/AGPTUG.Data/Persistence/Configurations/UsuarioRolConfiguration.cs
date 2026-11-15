namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRrol>
{
    public void Configure(EntityTypeBuilder<UsuarioRrol> builder)
    {
        builder.ToTable("UsuariosRoles");

        builder.HasKey(ur => new
        {
            ur.UsuarioId,
            ur.RolId
        });

        builder.HasOne(ur => ur.Usuario)
            .WithMany()
            .HasForeignKey(ur => ur.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ur => ur.Rol)
            .WithMany()
            .HasForeignKey(ur => ur.RolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}