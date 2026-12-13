using Etrx.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Auth.Infrastructure.Persistence.Configurations;

public class UserExternalLoginConfiguration : IEntityTypeConfiguration<UserExternalLogin>
{
    public void Configure(EntityTypeBuilder<UserExternalLogin> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Provider).IsRequired();
        builder.Property(x => x.ExternalUserId).IsRequired();
        builder.Property(x => x.LinkedAt).IsRequired();

        builder.HasQueryFilter(x => x.DeletedAt == null);

        builder.HasIndex(x => new { x.Provider, x.ExternalUserId })
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.ExternalLogins)
            .HasForeignKey(x => x.UserId);
    }
}
