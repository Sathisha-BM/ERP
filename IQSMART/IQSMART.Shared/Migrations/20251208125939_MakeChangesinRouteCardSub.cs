using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MakeChangesinRouteCardSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemInId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemOutId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Process_ProcessId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_RouteCard_RCId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemInId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_RCId",
                table: "RouteCardSub");

            migrationBuilder.RenameColumn(
                name: "ItemOutId",
                table: "RouteCardSub",
                newName: "VendorId");

            migrationBuilder.RenameColumn(
                name: "ItemInId",
                table: "RouteCardSub",
                newName: "SeqNo");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "RouteCardSub",
                newName: "RouteCardRCId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCardSub_ItemOutId",
                table: "RouteCardSub",
                newName: "IX_RouteCardSub_VendorId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCardSub_ItemId",
                table: "RouteCardSub",
                newName: "IX_RouteCardSub_RouteCardRCId");

            migrationBuilder.AlterColumn<int>(
                name: "RCId",
                table: "RouteCardSub",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProcessId",
                table: "RouteCardSub",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ProcessCost",
                table: "RouteCardSub",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "CycleTime",
                table: "RouteCardSub",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBOM",
                table: "RouteCardSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsInspection",
                table: "RouteCardSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "IssueQty",
                table: "RouteCardSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ItemIdIn",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemIdOut",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MachineId",
                table: "RouteCardSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "SettingTime",
                table: "RouteCardSub",
                type: "time",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemIdIn",
                table: "RouteCardSub",
                column: "ItemIdIn");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemIdOut",
                table: "RouteCardSub",
                column: "ItemIdOut");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_MachineId",
                table: "RouteCardSub",
                column: "MachineId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemIdIn",
                table: "RouteCardSub",
                column: "ItemIdIn",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemIdOut",
                table: "RouteCardSub",
                column: "ItemIdOut",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Machine_MachineId",
                table: "RouteCardSub",
                column: "MachineId",
                principalTable: "Machine",
                principalColumn: "MachineId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Process_ProcessId",
                table: "RouteCardSub",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_RouteCard_RouteCardRCId",
                table: "RouteCardSub",
                column: "RouteCardRCId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Vendor_VendorId",
                table: "RouteCardSub",
                column: "VendorId",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemIdIn",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Item_ItemIdOut",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Machine_MachineId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Process_ProcessId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_RouteCard_RouteCardRCId",
                table: "RouteCardSub");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteCardSub_Vendor_VendorId",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemIdIn",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_ItemIdOut",
                table: "RouteCardSub");

            migrationBuilder.DropIndex(
                name: "IX_RouteCardSub_MachineId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "CycleTime",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "IsBOM",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "IsInspection",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "IssueQty",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "ItemIdIn",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "ItemIdOut",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "SettingTime",
                table: "RouteCardSub");

            migrationBuilder.RenameColumn(
                name: "VendorId",
                table: "RouteCardSub",
                newName: "ItemOutId");

            migrationBuilder.RenameColumn(
                name: "SeqNo",
                table: "RouteCardSub",
                newName: "ItemInId");

            migrationBuilder.RenameColumn(
                name: "RouteCardRCId",
                table: "RouteCardSub",
                newName: "ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCardSub_VendorId",
                table: "RouteCardSub",
                newName: "IX_RouteCardSub_ItemOutId");

            migrationBuilder.RenameIndex(
                name: "IX_RouteCardSub_RouteCardRCId",
                table: "RouteCardSub",
                newName: "IX_RouteCardSub_ItemId");

            migrationBuilder.AlterColumn<int>(
                name: "RCId",
                table: "RouteCardSub",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ProcessId",
                table: "RouteCardSub",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProcessCost",
                table: "RouteCardSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemInId",
                table: "RouteCardSub",
                column: "ItemInId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_RCId",
                table: "RouteCardSub",
                column: "RCId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Item_ItemId",
                table: "RouteCardSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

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

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_Process_ProcessId",
                table: "RouteCardSub",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCardSub_RouteCard_RCId",
                table: "RouteCardSub",
                column: "RCId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
