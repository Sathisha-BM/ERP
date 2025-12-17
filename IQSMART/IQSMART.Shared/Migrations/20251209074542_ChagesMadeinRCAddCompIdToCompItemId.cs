using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChagesMadeinRCAddCompIdToCompItemId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard");

            migrationBuilder.RenameColumn(
                name: "CompId",
                table: "RouteCard",
                newName: "CompItemId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCard_CompId",
                table: "RouteCard",
                newName: "IX_RouteCard_CompItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCard_Item_CompItemId",
                table: "RouteCard",
                column: "CompItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCard_Item_CompItemId",
                table: "RouteCard");

            migrationBuilder.RenameColumn(
                name: "CompItemId",
                table: "RouteCard",
                newName: "CompId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCard_CompItemId",
                table: "RouteCard",
                newName: "IX_RouteCard_CompId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard",
                column: "CompId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
