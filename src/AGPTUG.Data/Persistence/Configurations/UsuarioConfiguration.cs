namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Contrasena)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(u => u.Correo)
            .IsUnique();
    }
}