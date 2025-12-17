using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignkeyinSubTabele : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_RouteCard_RouteCardRCId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_RouteCardRCId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "RouteCardRCId",
                table: "RouteCardSub");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_RCId",
                table: "RouteCardSub",
                column: "RCId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_RouteCard_RCId",
                table: "RouteCardSub",
                column: "RCId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_RouteCard_RCId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_RCId",
                table: "RouteCardSub");

            migrationBuilder.AddColumn<int>(
                name: "RouteCardRCId",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_RouteCardRCId",
                table: "RouteCardSub",
                column: "RouteCardRCId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_RouteCard_RouteCardRCId",
                table: "RouteCardSub",
                column: "RouteCardRCId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
