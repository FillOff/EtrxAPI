using Etrx.Core.Application.Constants;
using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("user_accounts");
        builder.HasKey(a => new { a.UserId, a.Source });
        builder.Property(a => a.Source).HasMaxLength(32).IsRequired();
        builder.Property(a => a.Handle).HasMaxLength(RequestLimits.MaxHandleLength).IsRequired();
        builder.HasIndex(a => new { a.Source, a.Handle });
    }
}
