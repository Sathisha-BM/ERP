using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangePurchPoTabelFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefMReqDate",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "RefMReqNo",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "RefQuoteDate",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "RefQuoteNo",
                table: "PurchPoSub");

            migrationBuilder.RenameColumn(
                name: "CancellationRemarksItem",
                table: "PurchPoSub",
                newName: "ItemCancelRemark");

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 2,
                column: "CanIssue",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ItemCancelRemark",
                table: "PurchPoSub",
                newName: "CancellationRemarksItem");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefMReqDate",
                table: "PurchPoSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefMReqNo",
                table: "PurchPoSub",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefQuoteDate",
                table: "PurchPoSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefQuoteNo",
                table: "PurchPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 2,
                column: "CanIssue",
                value: false);
        }
    }
}
