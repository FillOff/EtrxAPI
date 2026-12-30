using System.Reflection;
using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }

    public DbSet<Problem> Problems { get; set; }
    public DbSet<ProblemTranslation> ProblemTranslations { get; set; }
    public DbSet<Contest> Contests { get; set; }
    public DbSet<ContestTranslation> ContestTranslations { get; set; }
    public DbSet<User> Profiles { get; set; }
    public DbSet<UserHandleAlias> UserHandleAliases { get; set; }
    public DbSet<Submission> Submissions { get; set; }
    public DbSet<RanklistRow> RanklistRows { get; set; }
    public DbSet<ProblemResult> ProblemResults { get; set; }
    public DbSet<Tag> Tags { get; set; }

    public DbSet<UserProblemProgress> UserProblemProgress { get; set; }
    public DbSet<UserProblemSync> UserProblemSync { get; set; }
    public DbSet<UserProblemPreferences> UserProblemPreferences { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }
    public DbSet<UserPageFilters> UserPageFilters { get; set; }
    public DbSet<UserAccount> UserAccounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.Entity<User>().ToTable("users");
    }
}
