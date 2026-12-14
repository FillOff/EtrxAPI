using Etrx.Auth.Application.Constants;
using Etrx.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Etrx.Auth.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Role)
            .HasColumnType(ApplicationDbContext.UserRoleEnumName)
            .IsRequired();

        builder.Property(u => u.FirstName).HasMaxLength(AuthLimits.NameMaxLength);
        builder.Property(u => u.LastName).HasMaxLength(AuthLimits.NameMaxLength);

        builder.Property(u => u.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt).IsRequired();

        builder.HasQueryFilter(u => u.DeletedAt == null);

        builder.HasIndex(u => u.Email)
            .IsUnique();
    }
}
