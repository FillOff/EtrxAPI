using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserProblemPreferencesConfiguration : IEntityTypeConfiguration<UserProblemPreferences>
{
    public void Configure(EntityTypeBuilder<UserProblemPreferences> builder)
    {
        builder.HasKey(p => p.UserId);
        builder.Property(p => p.LadderFiltersJson).IsRequired();
        builder.Property(p => p.FiltersJson).IsRequired();
        builder.HasOne<User>().WithOne().HasForeignKey<UserProblemPreferences>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
