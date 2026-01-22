using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCancelDateinChangesMadeTabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefEnqDate",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "RefEnqNo",
                table: "MfgQuoteSub");

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelDate",
                table: "MfgQuote",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelDate",
                table: "MfgPo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShortClose",
                table: "MfgPo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 41,
                column: "ScreenName",
                value: "Sales Order");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryFeasibility_RefEnqId",
                table: "EnquiryFeasibility",
                column: "RefEnqId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryFeasibility_EnquirySales_RefEnqId",
                table: "EnquiryFeasibility",
                column: "RefEnqId",
                principalTable: "EnquirySales",
                principalColumn: "EnquiryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryFeasibility_EnquirySales_RefEnqId",
                table: "EnquiryFeasibility");

            migrationBuilder.DropIndex(
                name: "IX_EnquiryFeasibility_RefEnqId",
                table: "EnquiryFeasibility");

            migrationBuilder.DropColumn(
                name: "CancelDate",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "CancelDate",
                table: "MfgPo");

            migrationBuilder.DropColumn(
                name: "ShortClose",
                table: "MfgPo");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefEnqDate",
                table: "MfgQuoteSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefEnqNo",
                table: "MfgQuoteSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 41,
                column: "ScreenName",
                value: "Manufacturing PurchaseOrder");
        }
    }
}
