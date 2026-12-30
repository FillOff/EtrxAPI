using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public sealed class UserHandleAliasConfiguration : IEntityTypeConfiguration<UserHandleAlias>
{
    public void Configure(EntityTypeBuilder<UserHandleAlias> builder)
    {
        builder.ToTable("user_handle_aliases");
        builder.HasKey(a => a.Handle);
        builder.Property(a => a.Handle).HasMaxLength(100);
        builder.HasOne<User>().WithMany().HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_user_handle_aliases_users_user_id");
    }
}
