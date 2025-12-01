using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinRouteCardAndSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "BalanceQty",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "NextProcessQty",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "IsAutoProcessRC",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "IsCancelled",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "IsFinalized",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "IsManualProcessRC",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "IsSubProcessRC",
                table: "RouteCard");

            migrationBuilder.RenameColumn(
                name: "WithoutProcessQty",
                table: "RouteCardSub",
                newName: "TotalQty");

            migrationBuilder.RenameColumn(
                name: "ProdQty",
                table: "RouteCardSub",
                newName: "IssueQty");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "RouteCardSub",
                newName: "SubProcessId");

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalProcess",
                table: "RouteCardSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ItemInId",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemOutId",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessOrder",
                table: "RouteCardSub",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte>(
                name: "RcStatus",
                table: "RouteCard",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "RcType",
                table: "RouteCard",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemInId",
                table: "RouteCardSub",
                column: "ItemInId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemOutId",
                table: "RouteCardSub",
                column: "ItemOutId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemInId",
                table: "RouteCardSub",
                column: "ItemInId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemOutId",
                table: "RouteCardSub",
                column: "ItemOutId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemInId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemOutId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemInId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemOutId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "IsFinalProcess",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "ItemInId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "ItemOutId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "ProcessOrder",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "RcStatus",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "RcType",
                table: "RouteCard");

            migrationBuilder.RenameColumn(
                name: "TotalQty",
                table: "RouteCardSub",
                newName: "WithoutProcessQty");

            migrationBuilder.RenameColumn(
                name: "SubProcessId",
                table: "RouteCardSub",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "IssueQty",
                table: "RouteCardSub",
                newName: "ProdQty");

            migrationBuilder.AddColumn<decimal>(
                name: "BalanceQty",
                table: "RouteCardSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NextProcessQty",
                table: "RouteCardSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SourceType",
                table: "RouteCardSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "RouteCard",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoProcessRC",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCancelled",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalized",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsManualProcessRC",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSubProcessRC",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemId",
                table: "RouteCardSub",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemId",
                table: "RouteCardSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
