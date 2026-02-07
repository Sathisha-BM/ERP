using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteCardRelatedDieldsToPurchasePoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "PurchPoSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RefRcSubId",
                table: "PurchPoSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_ProcessId",
                table: "PurchPoSub",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_RefRcSubId",
                table: "PurchPoSub",
                column: "RefRcSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchPoSub_Process_ProcessId",
                table: "PurchPoSub",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchPoSub_RouteCardSub_RefRcSubId",
                table: "PurchPoSub",
                column: "RefRcSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchPoSub_Process_ProcessId",
                table: "PurchPoSub");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchPoSub_RouteCardSub_RefRcSubId",
                table: "PurchPoSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchPoSub_ProcessId",
                table: "PurchPoSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchPoSub_RefRcSubId",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "PurchPoSub");

            migrationBuilder.DropColumn(
                name: "RefRcSubId",
                table: "PurchPoSub");
        }
    }
}
