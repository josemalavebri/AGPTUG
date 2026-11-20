namespace AGPTUG.Data.Persistence.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.Nombre)
            .IsUnique();

        builder.HasMany(r => r.Usuarios)
            .WithOne(ur => ur.Rol)
            .HasForeignKey(ur => ur.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Rol
            {
                Id = 1,
                Nombre = "Revisor"
            },
            new Rol
            {
                Id = 2,
                Nombre = "Coordinador"
            },
            new Rol
            {
                Id = 3,
                Nombre = "Administrador"
            }
        );
    }
}
