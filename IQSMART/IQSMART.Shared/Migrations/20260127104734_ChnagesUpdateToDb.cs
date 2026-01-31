using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChnagesUpdateToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefMReqDate",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropColumn(
                name: "RefMReqNo",
                table: "EnquiryPurchasesub");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchasesub_RefMReqSubId",
                table: "EnquiryPurchasesub",
                column: "RefMReqSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchasesub_MaterialReqSub_RefMReqSubId",
                table: "EnquiryPurchasesub",
                column: "RefMReqSubId",
                principalTable: "MaterialReqSub",
                principalColumn: "MreqSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchasesub_MaterialReqSub_RefMReqSubId",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropIndex(
                name: "IX_EnquiryPurchasesub_RefMReqSubId",
                table: "EnquiryPurchasesub");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefMReqDate",
                table: "EnquiryPurchasesub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefMReqNo",
                table: "EnquiryPurchasesub",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
