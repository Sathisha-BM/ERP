using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesBomAssemblyDefFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostCentreID",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "PR",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "Stock",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "SubConPR",
                table: "AssmblyDef");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AssmblyDef",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostId",
                table: "AssmblyDef",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PRConvertedQty",
                table: "AssmblyDef",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StockConvertedQty",
                table: "AssmblyDef",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_AssmblyDef_CostId",
                table: "AssmblyDef",
                column: "CostId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssmblyDef_CostCenter_CostId",
                table: "AssmblyDef",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssmblyDef_CostCenter_CostId",
                table: "AssmblyDef");

            migrationBuilder.DropIndex(
                name: "IX_AssmblyDef_CostId",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "CostId",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "PRConvertedQty",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "StockConvertedQty",
                table: "AssmblyDef");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AssmblyDef",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "CostCentreID",
                table: "AssmblyDef",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "PR",
                table: "AssmblyDef",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Stock",
                table: "AssmblyDef",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubConPR",
                table: "AssmblyDef",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
