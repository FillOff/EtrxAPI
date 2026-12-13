using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Etrx.Core.Infrastructure.Persistence.Migrations
{
    public partial class AddDivisionToProblem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "division",
                table: "problems",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "division",
                table: "problems");
        }
    }
}
