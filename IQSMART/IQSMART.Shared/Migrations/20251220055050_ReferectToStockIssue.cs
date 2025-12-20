using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ReferectToStockIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StockIssueIssueId",
                table: "StockIssueTrack",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockIssueTrack_StockIssueIssueId",
                table: "StockIssueTrack",
                column: "StockIssueIssueId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockIssueTrack_StockIssue_StockIssueIssueId",
                table: "StockIssueTrack",
                column: "StockIssueIssueId",
                principalTable: "StockIssue",
                principalColumn: "IssueId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockIssueTrack_StockIssue_StockIssueIssueId",
                table: "StockIssueTrack");

            migrationBuilder.DropIndex(
                name: "IX_StockIssueTrack_StockIssueIssueId",
                table: "StockIssueTrack");

            migrationBuilder.DropColumn(
                name: "StockIssueIssueId",
                table: "StockIssueTrack");
        }
    }
}
