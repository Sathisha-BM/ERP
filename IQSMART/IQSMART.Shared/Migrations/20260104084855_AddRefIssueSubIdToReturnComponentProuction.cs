using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRefIssueSubIdToReturnComponentProuction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefIssueSubId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_RefIssueSubId",
                table: "ProductionReturnCompSub",
                column: "RefIssueSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionIssueCompSub_RefIssueSubId",
                table: "ProductionReturnCompSub",
                column: "RefIssueSubId",
                principalTable: "ProductionIssueCompSub",
                principalColumn: "IssueSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_ProductionIssueCompSub_RefIssueSubId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_RefIssueSubId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "RefIssueSubId",
                table: "ProductionReturnCompSub");
        }
    }
}
