using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesinProuctionIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemInId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemOutId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPo_RefPoId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RCSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_ItemInId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "BaseSlNo",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "ItemInId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "QtyIn",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "TranType",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "IsMultipleMode",
                table: "ProductionIssueComp");

            migrationBuilder.DropColumn(
                name: "IsSingleInMode",
                table: "ProductionIssueComp");

            migrationBuilder.DropColumn(
                name: "IsSingleOutMode",
                table: "ProductionIssueComp");

            migrationBuilder.RenameColumn(
                name: "RCSubId",
                table: "ProductionIssueCompSub",
                newName: "RcSubId");

            migrationBuilder.RenameColumn(
                name: "TempId",
                table: "ProductionIssueCompSub",
                newName: "RefPoSubId");

            migrationBuilder.RenameColumn(
                name: "RefPoId",
                table: "ProductionIssueCompSub",
                newName: "ProcessId");

            migrationBuilder.RenameColumn(
                name: "QtyOut",
                table: "ProductionIssueCompSub",
                newName: "Qty");

            migrationBuilder.RenameColumn(
                name: "ItemOutId",
                table: "ProductionIssueCompSub",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "ItemInBatchNo",
                table: "ProductionIssueCompSub",
                newName: "BatchNo");

            migrationBuilder.RenameColumn(
                name: "IsFirstInGroup",
                table: "ProductionIssueCompSub",
                newName: "IsEditable");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_RCSubId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_RcSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_RefPoId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_ProcessId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_ItemOutId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_ItemId");

            migrationBuilder.AlterColumn<decimal>(
                name: "BalQty",
                table: "ProductionIssueCompSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AddColumn<string>(
                name: "TransType",
                table: "ProductionIssueCompSub",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_RefPoSubId",
                table: "ProductionIssueCompSub",
                column: "RefPoSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemId",
                table: "ProductionIssueCompSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPoSub_RefPoSubId",
                table: "ProductionIssueCompSub",
                column: "RefPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_Process_ProcessId",
                table: "ProductionIssueCompSub",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RcSubId",
                table: "ProductionIssueCompSub",
                column: "RcSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPoSub_RefPoSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_Process_ProcessId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RcSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_RefPoSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "TransType",
                table: "ProductionIssueCompSub");

            migrationBuilder.RenameColumn(
                name: "RcSubId",
                table: "ProductionIssueCompSub",
                newName: "RCSubId");

            migrationBuilder.RenameColumn(
                name: "RefPoSubId",
                table: "ProductionIssueCompSub",
                newName: "TempId");

            migrationBuilder.RenameColumn(
                name: "Qty",
                table: "ProductionIssueCompSub",
                newName: "QtyOut");

            migrationBuilder.RenameColumn(
                name: "ProcessId",
                table: "ProductionIssueCompSub",
                newName: "RefPoId");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "ProductionIssueCompSub",
                newName: "ItemOutId");

            migrationBuilder.RenameColumn(
                name: "IsEditable",
                table: "ProductionIssueCompSub",
                newName: "IsFirstInGroup");

            migrationBuilder.RenameColumn(
                name: "BatchNo",
                table: "ProductionIssueCompSub",
                newName: "ItemInBatchNo");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_RcSubId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_RCSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_ProcessId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_RefPoId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionIssueCompSub_ItemId",
                table: "ProductionIssueCompSub",
                newName: "IX_ProductionIssueCompSub_ItemOutId");

            migrationBuilder.AlterColumn<decimal>(
                name: "BalQty",
                table: "ProductionIssueCompSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3,
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseSlNo",
                table: "ProductionIssueCompSub",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemInId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "QtyIn",
                table: "ProductionIssueCompSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TranType",
                table: "ProductionIssueCompSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMultipleMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSingleInMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSingleOutMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_ItemInId",
                table: "ProductionIssueCompSub",
                column: "ItemInId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemInId",
                table: "ProductionIssueCompSub",
                column: "ItemInId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_Item_ItemOutId",
                table: "ProductionIssueCompSub",
                column: "ItemOutId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPo_RefPoId",
                table: "ProductionIssueCompSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RCSubId",
                table: "ProductionIssueCompSub",
                column: "RCSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
