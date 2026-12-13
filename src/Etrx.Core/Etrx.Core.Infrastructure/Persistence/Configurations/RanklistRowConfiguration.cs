using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class RanklistRowConfiguration : IEntityTypeConfiguration<RanklistRow>
{
    public void Configure(EntityTypeBuilder<RanklistRow> builder)
    {
        builder.HasKey(rr => rr.Id);

        builder
            .HasMany(rr => rr.ProblemResults)
            .WithOne()
            .HasForeignKey(pr => new { pr.RanklistRowId });

        builder
            .HasIndex(rr => new { rr.ContestId, rr.PartyId, rr.ParticipantType })
            .IsUnique()
            .HasFilter("party_id IS NOT NULL");
    }
}
