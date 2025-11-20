using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeModifiedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefIssueSubId",
                table: "ProductionReturnAssySub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_RefIssueSubId",
                table: "ProductionReturnAssySub",
                column: "RefIssueSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssySub_ProductionIssueAssySub_RefIssueSubId",
                table: "ProductionReturnAssySub",
                column: "RefIssueSubId",
                principalTable: "ProductionIssueAssySub",
                principalColumn: "IssueSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssySub_ProductionIssueAssySub_RefIssueSubId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnAssySub_RefIssueSubId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropColumn(
                name: "RefIssueSubId",
                table: "ProductionReturnAssySub");
        }
    }
}
