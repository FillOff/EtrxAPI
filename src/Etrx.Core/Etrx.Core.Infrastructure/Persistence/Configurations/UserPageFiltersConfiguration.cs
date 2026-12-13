using Etrx.Core.Application.Constants;
using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserPageFiltersConfiguration : IEntityTypeConfiguration<UserPageFilters>
{
    public void Configure(EntityTypeBuilder<UserPageFilters> builder)
    {
        builder.ToTable("user_page_filters");
        builder.HasKey(f => new { f.UserId, f.Page });
        builder.Property(f => f.Page).HasMaxLength(UserSettingsValues.MaxValueLength * 2).IsRequired();
        builder.Property(f => f.FiltersJson).IsRequired();
    }
}
