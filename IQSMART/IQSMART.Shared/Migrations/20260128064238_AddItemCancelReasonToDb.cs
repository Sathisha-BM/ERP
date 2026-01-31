using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddItemCancelReasonToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CancelItemReason",
                table: "PurchaseSCNSub",
                newName: "ItemCancelReason");

            migrationBuilder.AddColumn<string>(
                name: "CancelBy",
                table: "PurchaseSCN",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelDate",
                table: "PurchaseSCN",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelBy",
                table: "PurchaseSCN");

            migrationBuilder.DropColumn(
                name: "CancelDate",
                table: "PurchaseSCN");

            migrationBuilder.RenameColumn(
                name: "ItemCancelReason",
                table: "PurchaseSCNSub",
                newName: "CancelItemReason");
        }
    }
}
