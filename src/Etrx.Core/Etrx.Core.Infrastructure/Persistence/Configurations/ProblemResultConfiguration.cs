using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class ProblemResultConfiguration : IEntityTypeConfiguration<ProblemResult>
{
    public void Configure(EntityTypeBuilder<ProblemResult> builder)
    {
        builder.HasKey(pr => pr.Id);

        builder
            .HasIndex(pr => new { pr.RanklistRowId, pr.Index })
            .IsUnique();
    }
}
