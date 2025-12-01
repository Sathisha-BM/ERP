using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCostIdToRouteCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CostId",
                table: "RouteCard",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_CostId",
                table: "RouteCard",
                column: "CostId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteCard_CostCenter_CostId",
                table: "RouteCard",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteCard_CostCenter_CostId",
                table: "RouteCard");

            migrationBuilder.DropIndex(
                name: "IX_RouteCard_CostId",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "CostId",
                table: "RouteCard");
        }
    }
}
