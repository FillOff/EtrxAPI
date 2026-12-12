using Etrx.Core.Application.Constants;
using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("user_settings");
        builder.HasKey(s => s.UserId);
        builder.Property(s => s.Language).HasMaxLength(UserSettingsValues.MaxValueLength).IsRequired();
        builder.Property(s => s.Theme).HasMaxLength(UserSettingsValues.MaxValueLength).IsRequired();
        builder.Property(s => s.CollapsedFilterPanels).HasMaxLength(UserSettingsValues.MaxFilterPanelsLength).IsRequired().HasDefaultValue(string.Empty);
    }
}
