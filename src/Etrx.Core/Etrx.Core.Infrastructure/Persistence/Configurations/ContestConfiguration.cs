using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class ContestConfiguration : IEntityTypeConfiguration<Contest>
{
    public void Configure(EntityTypeBuilder<Contest> builder)
    {
        builder.HasKey(c => c.Id);

        builder
            .HasMany(c => c.ContestTranslations)
            .WithOne()
            .HasForeignKey(ct => ct.ContestId);

        builder
            .HasIndex(c => c.ContestId)
            .IsUnique();
    }
}