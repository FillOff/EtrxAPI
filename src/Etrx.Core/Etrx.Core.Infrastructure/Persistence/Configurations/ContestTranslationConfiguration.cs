using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class ContestTranslationConfiguration : IEntityTypeConfiguration<ContestTranslation>
{
    public void Configure(EntityTypeBuilder<ContestTranslation> builder)
    {
        builder.HasKey(ct => ct.Id);

        builder
            .HasIndex(ct => new { ct.ContestId, ct.LanguageCode })
            .IsUnique();
    }
}
