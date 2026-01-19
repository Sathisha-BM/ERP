using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesinPurchaseQuotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemStatus",
                table: "PurchaseQuoteSub");

            migrationBuilder.DropColumn(
                name: "RefEnqDate",
                table: "PurchaseQuoteSub");

            migrationBuilder.DropColumn(
                name: "RefEnqNo",
                table: "PurchaseQuoteSub");

            migrationBuilder.AddColumn<bool>(
                name: "ItemShortClose",
                table: "PurchaseQuoteSub",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemShortClose",
                table: "PurchaseQuoteSub");

            migrationBuilder.AddColumn<string>(
                name: "ItemStatus",
                table: "PurchaseQuoteSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefEnqDate",
                table: "PurchaseQuoteSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefEnqNo",
                table: "PurchaseQuoteSub",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
