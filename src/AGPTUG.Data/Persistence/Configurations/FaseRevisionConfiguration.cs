using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class FaseRevisionConfiguration : IEntityTypeConfiguration<FaseRevision>
{
    public void Configure(EntityTypeBuilder<FaseRevision> builder)
    {
        builder.ToTable("FasesRevisiones");

        builder.HasKey(fr => fr.Id);

        builder.Property(fr => fr.FechaInicio)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(fr => new
        {
            fr.RevisionId,
            fr.FaseId
        })
        .IsUnique();

        builder.HasOne(fr => fr.Revision)
            .WithMany(r => r.Fases)
            .HasForeignKey(fr => fr.RevisionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fr => fr.Fase)
            .WithMany(f => f.Revisiones)
            .HasForeignKey(fr => fr.FaseId)
            .OnDelete(DeleteBehavior.Restrict);


    }
}
