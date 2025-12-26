using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SomeFieldsArechanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueAssy_IssueId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueComp_ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueComp_IssueId",
                table: "ProductionIssueCompSub",
                column: "IssueId",
                principalTable: "ProductionIssueComp",
                principalColumn: "IssueId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueComp_IssueId",
                table: "ProductionIssueCompSub");

            migrationBuilder.AddColumn<int>(
                name: "ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub",
                column: "ProductionIssueCompIssueId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueAssy_IssueId",
                table: "ProductionIssueCompSub",
                column: "IssueId",
                principalTable: "ProductionIssueAssy",
                principalColumn: "IssueId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_ProductionIssueComp_ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub",
                column: "ProductionIssueCompIssueId",
                principalTable: "ProductionIssueComp",
                principalColumn: "IssueId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
