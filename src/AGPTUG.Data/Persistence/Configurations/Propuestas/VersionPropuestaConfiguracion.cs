
using AGPTUG.Data.Persistence.Entities.Pilotos;
using AGPTUG.Data.Persistence.Entities.Propuestas;
using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Propuestas;

public class VersionPropuestaConfiguracion
    : IEntityTypeConfiguration<VersionPropuesta>
{
    public void Configure(EntityTypeBuilder<VersionPropuesta> builder)
    {
        builder.ToTable("VersionesPropuestas", table =>
        {
            table.HasCheckConstraint(
                "CK_VersionesPropuestas_NumeroVersion",
                "[NumeroVersion] > 0");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PropuestaId)
            .IsRequired();

        builder.Property(e => e.NumeroVersion)
            .IsRequired();

        builder.Property(e => e.VersionAnteriorId)
            .IsRequired(false);

        builder.Property(e => e.SublineaInvestigacionId)
            .IsRequired();

        builder.Property(e => e.DocenteAuspicia)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.TieneDocenteAuspiciante)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.EsProyectoFci)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.NombreFci)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(e => e.Titulo)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(e => e.ObjetivoGeneral)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(e => e.ObjetivosEspecificos)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(e => e.Alcance)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(e => e.Documento)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.EsActual)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(e => new
        {
            e.PropuestaId,
            e.NumeroVersion
        }).IsUnique();

        builder.HasIndex(e => e.PropuestaId)
            .IsUnique()
            .HasFilter("[EsActual] = 1");

        builder.HasIndex(e => e.VersionAnteriorId);

        builder.HasIndex(e => e.SublineaInvestigacionId);

        builder.HasOne(e => e.Propuesta)
            .WithMany(e => e.Versiones)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.VersionAnterior)
            .WithMany(e => e.VersionesPosteriores)
            .HasForeignKey(e => e.VersionAnteriorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.SublineaInvestigacion)
            .WithMany(e => e.VersionesPropuesta)
            .HasForeignKey(e => e.SublineaInvestigacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Piloto)
            .WithOne(e => e.VersionAprobada)
            .HasForeignKey<Piloto>(e => e.VersionAprobadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Revision)
            .WithOne(e => e.VersionPropuesta)
            .HasForeignKey<Revision>(e => e.VersionPropuestaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
