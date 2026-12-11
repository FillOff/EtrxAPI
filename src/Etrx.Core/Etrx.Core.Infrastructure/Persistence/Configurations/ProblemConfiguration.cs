using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class ProblemConfiguration : IEntityTypeConfiguration<Problem>
{
    public void Configure(EntityTypeBuilder<Problem> builder)
    {
        builder.HasKey(p => p.Id);

        builder
            .HasMany(p => p.ProblemTranslations)
            .WithOne()
            .HasForeignKey(pt => pt.ProblemId);

        builder
            .HasOne(p => p.Contest)
            .WithMany()
            .HasForeignKey(p => p.GuidContestId);

        builder
            .HasMany(x => x.Tags)
            .WithMany(x => x.Problems);

        builder
            .HasIndex(p => new { p.ContestId, p.Index })
            .IsUnique();
    }
}
