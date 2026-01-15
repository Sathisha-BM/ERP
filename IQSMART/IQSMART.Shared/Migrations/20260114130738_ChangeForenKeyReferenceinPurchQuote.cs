using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeForenKeyReferenceinPurchQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefEnqSubId",
                table: "PurchaseQuoteSub",
                newName: "RefEnqVendorAssignId");

            migrationBuilder.RenameColumn(
                name: "SubId",
                table: "EnquiryPurchaseVendorAssign",
                newName: "EnqPurchVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuoteSub_RefEnqVendorAssignId",
                table: "PurchaseQuoteSub",
                column: "RefEnqVendorAssignId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseQuoteSub_EnquiryPurchaseVendorAssign_RefEnqVendorAssignId",
                table: "PurchaseQuoteSub",
                column: "RefEnqVendorAssignId",
                principalTable: "EnquiryPurchaseVendorAssign",
                principalColumn: "EnqPurchVendorId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseQuoteSub_EnquiryPurchaseVendorAssign_RefEnqVendorAssignId",
                table: "PurchaseQuoteSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseQuoteSub_RefEnqVendorAssignId",
                table: "PurchaseQuoteSub");

            migrationBuilder.RenameColumn(
                name: "RefEnqVendorAssignId",
                table: "PurchaseQuoteSub",
                newName: "RefEnqSubId");

            migrationBuilder.RenameColumn(
                name: "EnqPurchVendorId",
                table: "EnquiryPurchaseVendorAssign",
                newName: "SubId");
        }
    }
}
