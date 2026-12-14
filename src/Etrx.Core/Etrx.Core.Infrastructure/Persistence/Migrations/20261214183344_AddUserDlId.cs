using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Etrx.Core.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserDlId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "dl_id",
                table: "users",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_dl_id",
                table: "users",
                column: "dl_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_users_dl_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "dl_id",
                table: "users");
        }
    }
}
