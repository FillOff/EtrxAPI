using Etrx.Core.Application.Constants;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Etrx.Core.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

using Npgsql;

// A disposable PostgreSQL test DB is required. Never run synthetic data on production.
var connection = Environment.GetEnvironmentVariable("ETRX_HANDLE_TEST_CONNECTION")
    ?? throw new InvalidOperationException("Set ETRX_HANDLE_TEST_CONNECTION for an isolated PostgreSQL database.");
if (!new NpgsqlConnectionStringBuilder(connection).Database!.StartsWith("etrx_handle_test_", StringComparison.Ordinal))
    throw new InvalidOperationException("Refusing to run fixtures outside an etrx_handle_test_* database.");

var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseNpgsql(connection).UseSnakeCaseNamingConvention().Options;
await using var db = new ApplicationDbContext(options);
if (db.Database.HasPendingModelChanges())
{
    var snapshot = db.GetService<IMigrationsAssembly>().ModelSnapshot!.Model;
    var initialized = db.GetService<IModelRuntimeInitializer>().Initialize(snapshot, designTime: true);
    var target = db.GetService<IDesignTimeModel>().Model;
    var operations = db.GetService<IMigrationsModelDiffer>().GetDifferences(initialized.GetRelationalModel(), target.GetRelationalModel());
    foreach (var command in db.GetService<IMigrationsSqlGenerator>().Generate(operations, target))
        Console.WriteLine(command.CommandText);
    throw new Exception("EF snapshot does not match model.");
}
await db.Database.MigrateAsync();
var repo = new UsersRepository(db);

void Check(bool condition, string description)
{
    if (!condition) throw new Exception("FAIL: " + description);
    Console.WriteLine("PASS: " + description);
}

var suffix = Guid.NewGuid().ToString("N")[..12];
var old = new User { Handle = "old_" + suffix, RegistrationTimeSeconds = 123456789, FirstName = "Fixture", DlId = 991231234 };
var duplicate = new User { Handle = "new_" + suffix, RegistrationTimeSeconds = old.RegistrationTimeSeconds };
var independent = new User { Handle = "other_" + suffix, RegistrationTimeSeconds = old.RegistrationTimeSeconds + 1, FirstName = old.FirstName };
var authUserId = Guid.NewGuid();
var contest = new Contest { ContestId = -999123, Source = Sources.Codeforces };
var row = new RanklistRow { ContestId = contest.ContestId, Handle = old.Handle,
    MemberHandles = [old.Handle, independent.Handle], ParticipantType = "CONTESTANT", PartyId = 9123123 };
var problem = new ProblemResult { RanklistRowId = row.Id, Index = "A", Points = 100 };
db.AddRange(old, duplicate, independent, contest, row, problem,
    new UserAccount { UserId = authUserId, Source = Sources.Codeforces, Handle = old.Handle, LinkedAt = DateTimeOffset.UtcNow },
    new Submission { SubmissionId = 999123456001, UserId = old.Id, ContestId = contest.ContestId, Index = "A", Verdict = "OK" },
    new Submission { SubmissionId = 999123456002, UserId = duplicate.Id, ContestId = contest.ContestId, Index = "B", Verdict = "OK" });
await db.SaveChangesAsync();
db.ChangeTracker.Clear();

var current = await repo.ReconcileCodeforcesHandlesAsync(duplicate.Handle, old.RegistrationTimeSeconds, [old.Handle, duplicate.Handle]);
Check(current?.Id == old.Id && current.DlId == old.DlId, "original ID and DL link retained");
Check(!await db.Profiles.AnyAsync(u => u.Id == duplicate.Id), "duplicate removed");
Check(await db.Submissions.CountAsync(s => s.UserId == old.Id) == 2, "both submissions preserved and moved");
Check(await db.UserAccounts.AnyAsync(a => a.UserId == authUserId && a.Handle == duplicate.Handle), "linked account handle updated without re-keying Auth user");
Check(await db.RanklistRows.AnyAsync(r => r.Id == row.Id && r.Handle == duplicate.Handle &&
    r.MemberHandles.Contains(duplicate.Handle) && r.MemberHandles.Contains(independent.Handle)), "ranklist ID and team members preserved");
Check(await db.ProblemResults.AnyAsync(r => r.Id == problem.Id && r.Points == 100), "historic problem result preserved");
Check((await repo.GetByHandleAsync(old.Handle.ToUpperInvariant()))?.Id == old.Id, "historical alias resolves case-insensitively");
Check((await repo.ReconcileCodeforcesHandlesAsync(duplicate.Handle, old.RegistrationTimeSeconds, [old.Handle]))?.Id == old.Id, "idempotent repeat");
var next = "next_" + suffix;
Check((await repo.ReconcileCodeforcesHandlesAsync(next, old.RegistrationTimeSeconds, [duplicate.Handle]))?.Id == old.Id, "second rename preserves ID");
Check((await repo.GetByHandleAsync(old.Handle))?.Handle == next && (await repo.GetByHandleAsync(duplicate.Handle))?.Handle == next, "all historical aliases resolve after second rename");
bool rejected = false;
try { await repo.ReconcileCodeforcesHandlesAsync(next, old.RegistrationTimeSeconds, [independent.Handle]); }
catch (InvalidOperationException) { rejected = true; }
Check(rejected && await db.Profiles.AnyAsync(u => u.Id == independent.Id), "conflicting identity rejected without deleting data");
Check(await db.Submissions.CountAsync(s => s.UserId == old.Id) == 2, "repeat and rejected merge leave submissions intact");
var noDlOld = new User { Handle = "plain_old_" + suffix, RegistrationTimeSeconds = 223456789 };
var noDlNew = new User { Handle = "plain_new_" + suffix, RegistrationTimeSeconds = noDlOld.RegistrationTimeSeconds };
var sameTimestamp = new User { Handle = "unrelated_" + suffix, RegistrationTimeSeconds = noDlOld.RegistrationTimeSeconds };
db.AddRange(noDlOld, noDlNew, sameTimestamp);
await db.SaveChangesAsync();
db.ChangeTracker.Clear();
Check((await repo.ReconcileCodeforcesHandlesAsync(noDlNew.Handle, noDlOld.RegistrationTimeSeconds,
    [noDlOld.Handle, noDlNew.Handle]))?.Id == noDlOld.Id, "original ID retained without a DL link");
Check(await db.Profiles.AnyAsync(u => u.Id == sameTimestamp.Id), "same timestamp alone never merges another account");
var upper = noDlNew.Handle.ToUpperInvariant();
Check((await repo.ReconcileCodeforcesHandlesAsync(upper, noDlOld.RegistrationTimeSeconds,
    [noDlNew.Handle]))?.Id == noDlOld.Id, "case-only rename retains ID");
Check((await repo.GetByHandleAsync(noDlOld.Handle))?.Handle == upper, "old alias follows case-only rename");
Console.WriteLine("All handle reconciliation smoke checks passed.");
