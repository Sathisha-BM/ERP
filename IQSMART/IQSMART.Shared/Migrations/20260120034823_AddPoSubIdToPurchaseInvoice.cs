using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPoSubIdToPurchaseInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefPoSubId",
                table: "PurchaseInvoiceSub",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "DiscAmtOrPer",
                table: "PurchaseInvoice",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceSub_RefPoSubId",
                table: "PurchaseInvoiceSub",
                column: "RefPoSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPo_RefPoSubId",
                table: "PurchaseInvoiceSub",
                column: "RefPoSubId",
                principalTable: "PurchPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceSub_PurchPo_RefPoSubId",
                table: "PurchaseInvoiceSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoiceSub_RefPoSubId",
                table: "PurchaseInvoiceSub");

            migrationBuilder.DropColumn(
                name: "RefPoSubId",
                table: "PurchaseInvoiceSub");

            migrationBuilder.AlterColumn<bool>(
                name: "DiscAmtOrPer",
                table: "PurchaseInvoice",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
