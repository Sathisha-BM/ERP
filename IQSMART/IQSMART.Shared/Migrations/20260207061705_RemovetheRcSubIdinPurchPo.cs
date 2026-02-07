using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemovetheRcSubIdinPurchPo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchPoSub_RouteCardSub_RefRcSubId",
                table: "PurchPoSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchPoSub_RefRcSubId",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "RefRcSubId",
                table: "PurchPoSub");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefRcSubId",
                table: "PurchPoSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_RefRcSubId",
                table: "PurchPoSub",
                column: "RefRcSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchPoSub_RouteCardSub_RefRcSubId",
                table: "PurchPoSub",
                column: "RefRcSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
