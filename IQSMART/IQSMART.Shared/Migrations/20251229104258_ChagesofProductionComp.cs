using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChagesofProductionComp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack",
                column: "ProductionReturnCompReturnId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompTrack_ProductionReturnComp_ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack",
                column: "ProductionReturnCompReturnId",
                principalTable: "ProductionReturnComp",
                principalColumn: "ReturnId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompTrack_ProductionReturnComp_ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompTrack_ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack");

            migrationBuilder.DropColumn(
                name: "ProductionReturnCompReturnId",
                table: "ProductionReturnCompTrack");
        }
    }
}
