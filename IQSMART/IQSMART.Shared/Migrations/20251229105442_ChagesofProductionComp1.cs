using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChagesofProductionComp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnAssy_ReturnId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnComp_ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnComp_ReturnId",
                table: "ProductionReturnCompSub",
                column: "ReturnId",
                principalTable: "ProductionReturnComp",
                principalColumn: "ReturnId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnComp_ReturnId",
                table: "ProductionReturnCompSub");

            migrationBuilder.AddColumn<int>(
                name: "ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub",
                column: "ProductionReturnCompReturnId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnAssy_ReturnId",
                table: "ProductionReturnCompSub",
                column: "ReturnId",
                principalTable: "ProductionReturnAssy",
                principalColumn: "ReturnId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionReturnComp_ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub",
                column: "ProductionReturnCompReturnId",
                principalTable: "ProductionReturnComp",
                principalColumn: "ReturnId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
