using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Configurations;

public class UserProblemProgressConfiguration : IEntityTypeConfiguration<UserProblemProgress>
{
    public void Configure(EntityTypeBuilder<UserProblemProgress> builder)
    {
        builder.ToTable("user_problem_progress");
        builder.HasKey(p => new { p.UserId, p.ContestId, p.Index });
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

