using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeForeignKeyReferenceOfPurchasePoToPurchPoSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPo_RefPoSubId",
                table: "PurchaseInvoiceSub");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPoSub_RefPoSubId",
                table: "PurchaseInvoiceSub",
                column: "RefPoSubId",
                principalTable: "PurchPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPoSub_RefPoSubId",
                table: "PurchaseInvoiceSub");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPo_RefPoSubId",
                table: "PurchaseInvoiceSub",
                column: "RefPoSubId",
                principalTable: "PurchPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
