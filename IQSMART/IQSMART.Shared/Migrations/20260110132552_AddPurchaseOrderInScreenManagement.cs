using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseOrderInScreenManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 76,
                column: "ScreenName",
                value: "Purchase Order");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 76,
                column: "ScreenName",
                value: "PurchaseOrder");
        }
    }
}
