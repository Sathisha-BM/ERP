using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChageRouteCradIdToRCId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_RouteCardSub_RouteCardProcessId",
                table: "ProductionLog");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_RouteCard_RouteCardId",
                table: "ProductionLog");

            migrationBuilder.RenameColumn(
                name: "RouteCardProcessId",
                table: "ProductionLog",
                newName: "RCProcessId");

            migrationBuilder.RenameColumn(
                name: "RouteCardId",
                table: "ProductionLog",
                newName: "RCId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionLog_RouteCardProcessId",
                table: "ProductionLog",
                newName: "IX_ProductionLog_RCProcessId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionLog_RouteCardId",
                table: "ProductionLog",
                newName: "IX_ProductionLog_RCId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_RouteCardSub_RCProcessId",
                table: "ProductionLog",
                column: "RCProcessId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_RouteCard_RCId",
                table: "ProductionLog",
                column: "RCId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_RouteCardSub_RCProcessId",
                table: "ProductionLog");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_RouteCard_RCId",
                table: "ProductionLog");

            migrationBuilder.RenameColumn(
                name: "RCProcessId",
                table: "ProductionLog",
                newName: "RouteCardProcessId");

            migrationBuilder.RenameColumn(
                name: "RCId",
                table: "ProductionLog",
                newName: "RouteCardId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionLog_RCProcessId",
                table: "ProductionLog",
                newName: "IX_ProductionLog_RouteCardProcessId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionLog_RCId",
                table: "ProductionLog",
                newName: "IX_ProductionLog_RouteCardId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_RouteCardSub_RouteCardProcessId",
                table: "ProductionLog",
                column: "RouteCardProcessId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_RouteCard_RouteCardId",
                table: "ProductionLog",
                column: "RouteCardId",
                principalTable: "RouteCard",
                principalColumn: "RCId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
