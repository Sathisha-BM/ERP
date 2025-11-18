using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRejectionAndReturnToProductionReturnAssy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionSCNAssySub_ProductionReturnAssy_RefReturnId",
                table: "ProductionSCNAssySub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionSCNAssySub_RefReturnId",
                table: "ProductionSCNAssySub");

            migrationBuilder.DropColumn(
                name: "RefReturnId",
                table: "ProductionSCNAssySub");

            migrationBuilder.AddColumn<int>(
                name: "RefReturnSubId",
                table: "ProductionSCNAssySub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Rejection",
                table: "ProductionReturnAssy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Return",
                table: "ProductionReturnAssy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_RefReturnSubId",
                table: "ProductionSCNAssySub",
                column: "RefReturnSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionSCNAssySub_ProductionReturnAssySub_RefReturnSubId",
                table: "ProductionSCNAssySub",
                column: "RefReturnSubId",
                principalTable: "ProductionReturnAssySub",
                principalColumn: "ReturnSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionSCNAssySub_ProductionReturnAssySub_RefReturnSubId",
                table: "ProductionSCNAssySub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionSCNAssySub_RefReturnSubId",
                table: "ProductionSCNAssySub");

            migrationBuilder.DropColumn(
                name: "RefReturnSubId",
                table: "ProductionSCNAssySub");

            migrationBuilder.DropColumn(
                name: "Rejection",
                table: "ProductionReturnAssy");

            migrationBuilder.DropColumn(
                name: "Return",
                table: "ProductionReturnAssy");

            migrationBuilder.AddColumn<int>(
                name: "RefReturnId",
                table: "ProductionSCNAssySub",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_RefReturnId",
                table: "ProductionSCNAssySub",
                column: "RefReturnId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionSCNAssySub_ProductionReturnAssy_RefReturnId",
                table: "ProductionSCNAssySub",
                column: "RefReturnId",
                principalTable: "ProductionReturnAssy",
                principalColumn: "ReturnId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
