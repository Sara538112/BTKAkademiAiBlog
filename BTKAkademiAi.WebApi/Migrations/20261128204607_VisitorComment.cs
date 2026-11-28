using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BTKAkademiAi.Migrations
{
    /// <inheritdoc />
    public partial class VisitorComment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VisitorEmail",
                table: "Comments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisitorName",
                table: "Comments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisitorEmail",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "VisitorName",
                table: "Comments");
        }
    }
}
