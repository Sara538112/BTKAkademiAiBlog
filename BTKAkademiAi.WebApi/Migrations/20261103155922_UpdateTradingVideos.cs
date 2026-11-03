using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BTKAkademiAi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTradingVideos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TradingVideos_Categories_categoryId",
                table: "TradingVideos");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "TradingVideos");

            migrationBuilder.RenameColumn(
                name: "categoryId",
                table: "TradingVideos",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_TradingVideos_categoryId",
                table: "TradingVideos",
                newName: "IX_TradingVideos_CategoryId");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "TradingVideos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TradingVideos_Categories_CategoryId",
                table: "TradingVideos",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "categoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TradingVideos_Categories_CategoryId",
                table: "TradingVideos");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "TradingVideos",
                newName: "categoryId");

            migrationBuilder.RenameIndex(
                name: "IX_TradingVideos_CategoryId",
                table: "TradingVideos",
                newName: "IX_TradingVideos_categoryId");

            migrationBuilder.AlterColumn<int>(
                name: "categoryId",
                table: "TradingVideos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "TradingVideos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TradingVideos_Categories_categoryId",
                table: "TradingVideos",
                column: "categoryId",
                principalTable: "Categories",
                principalColumn: "categoryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
