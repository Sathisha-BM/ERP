using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChagesMadeinRCNullables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "RejReason",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "RewReason",
                table: "RouteCardSub");

            migrationBuilder.AlterColumn<int>(
                name: "CompId",
                table: "RouteCard",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard",
                column: "CompId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard");

            migrationBuilder.AddColumn<string>(
                name: "RejReason",
                table: "RouteCardSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RewReason",
                table: "RouteCardSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CompId",
                table: "RouteCard",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCard_Item_CompId",
                table: "RouteCard",
                column: "CompId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
