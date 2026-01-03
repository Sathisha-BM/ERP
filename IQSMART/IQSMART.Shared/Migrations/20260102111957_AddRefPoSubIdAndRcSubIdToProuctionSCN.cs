using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRefPoSubIdAndRcSubIdToProuctionSCN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PoSubId",
                table: "ProductionSCNCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RcSubId",
                table: "ProductionSCNCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_PoSubId",
                table: "ProductionSCNCompSub",
                column: "PoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_RcSubId",
                table: "ProductionSCNCompSub",
                column: "RcSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionSCNCompSub_MfgPoSub_PoSubId",
                table: "ProductionSCNCompSub",
                column: "PoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionSCNCompSub_RouteCardSub_RcSubId",
                table: "ProductionSCNCompSub",
                column: "RcSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionSCNCompSub_MfgPoSub_PoSubId",
                table: "ProductionSCNCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionSCNCompSub_RouteCardSub_RcSubId",
                table: "ProductionSCNCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionSCNCompSub_PoSubId",
                table: "ProductionSCNCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionSCNCompSub_RcSubId",
                table: "ProductionSCNCompSub");

            migrationBuilder.DropColumn(
                name: "PoSubId",
                table: "ProductionSCNCompSub");

            migrationBuilder.DropColumn(
                name: "RcSubId",
                table: "ProductionSCNCompSub");
        }
    }
}
