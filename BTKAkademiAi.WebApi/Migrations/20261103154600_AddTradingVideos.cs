using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BTKAkademiAi.Migrations
{
    /// <inheritdoc />
    public partial class AddTradingVideos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "TradingVideos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "categoryId",
                table: "TradingVideos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TradingVideos_categoryId",
                table: "TradingVideos",
                column: "categoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_TradingVideos_Categories_categoryId",
                table: "TradingVideos",
                column: "categoryId",
                principalTable: "Categories",
                principalColumn: "categoryId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TradingVideos_Categories_categoryId",
                table: "TradingVideos");

            migrationBuilder.DropIndex(
                name: "IX_TradingVideos_categoryId",
                table: "TradingVideos");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "TradingVideos");

            migrationBuilder.DropColumn(
                name: "categoryId",
                table: "TradingVideos");
        }
    }
}
