using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinProductionAssyAndSubAnsTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueAssy_Customer_CustId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueAssy_Item_AssyId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueAssy_JobOrder_JobId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueAssy_AssyId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueAssy_CustId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueAssy_JobId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropColumn(
                name: "AssyId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropColumn(
                name: "CustId",
                table: "ProductionIssueAssy");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "ProductionIssueAssy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssyId",
                table: "ProductionIssueAssy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustId",
                table: "ProductionIssueAssy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "ProductionIssueAssy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssy_AssyId",
                table: "ProductionIssueAssy",
                column: "AssyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssy_CustId",
                table: "ProductionIssueAssy",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssy_JobId",
                table: "ProductionIssueAssy",
                column: "JobId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueAssy_Customer_CustId",
                table: "ProductionIssueAssy",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueAssy_Item_AssyId",
                table: "ProductionIssueAssy",
                column: "AssyId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueAssy_JobOrder_JobId",
                table: "ProductionIssueAssy",
                column: "JobId",
                principalTable: "JobOrder",
                principalColumn: "JobId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
