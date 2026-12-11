using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserProblemSyncConfiguration : IEntityTypeConfiguration<UserProblemSync>
{
    public void Configure(EntityTypeBuilder<UserProblemSync> builder)
    {
        builder.ToTable("user_problem_sync");
        builder.HasKey(p => p.UserId);
        builder.HasOne<User>().WithOne().HasForeignKey<UserProblemSync>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
