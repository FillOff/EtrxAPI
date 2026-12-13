using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class ProblemTranslationConfiguration : IEntityTypeConfiguration<ProblemTranslation>
{
    public void Configure(EntityTypeBuilder<ProblemTranslation> builder)
    {
        builder.HasKey(pt => pt.Id);

        builder
            .HasIndex(pt => new { pt.ProblemId, pt.LanguageCode })
            .IsUnique();
    }
}
