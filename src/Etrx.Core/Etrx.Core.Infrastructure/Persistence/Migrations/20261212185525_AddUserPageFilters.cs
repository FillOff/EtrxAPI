using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Etrx.Core.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261212185525_AddUserPageFilters")]
public class AddUserPageFilters : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.CreateTable(
            name: "user_page_filters",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                page = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                filters_json = table.Column<string>(type: "text", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_user_page_filters", x => new { x.user_id, x.page }));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "user_page_filters");
}
