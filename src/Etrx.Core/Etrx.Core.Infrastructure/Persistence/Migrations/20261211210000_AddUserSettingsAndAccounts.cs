using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Etrx.Core.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261211210000_AddUserSettingsAndAccounts")]
public class AddUserSettingsAndAccounts : Migration
{
    private static readonly string[] UserTables = ["user_problem_preferences", "user_problem_progress", "user_problem_sync"];

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var table in UserTables)
        {
            migrationBuilder.Sql($"""
                ALTER TABLE {table} DROP CONSTRAINT IF EXISTS fk_{table}_users_user_id;
                ALTER TABLE {table} DROP CONSTRAINT IF EXISTS fk_{table}_profiles_user_id;
                """);
        }

        migrationBuilder.CreateTable(
            name: "user_settings",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                language = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                theme = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_user_settings", x => x.user_id));

        migrationBuilder.CreateTable(
            name: "user_accounts",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                handle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                linked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_user_accounts", x => new { x.user_id, x.source }));

        migrationBuilder.CreateIndex(
            name: "ix_user_accounts_source_handle",
            table: "user_accounts",
            columns: ["source", "handle"]);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "user_accounts");
        migrationBuilder.DropTable(name: "user_settings");

        foreach (var table in UserTables)
        {
            migrationBuilder.Sql($"""
                DELETE FROM {table} t WHERE NOT EXISTS (SELECT 1 FROM users u WHERE u.id = t.user_id);
                ALTER TABLE {table} ADD CONSTRAINT fk_{table}_profiles_user_id
                    FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE;
                """);
        }
    }
}
