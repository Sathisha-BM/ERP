using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProuctionComponentMissingFieldsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefPoId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_RefPoId",
                table: "ProductionIssueCompSub",
                column: "RefPoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPo_RefPoId",
                table: "ProductionIssueCompSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_MfgPo_RefPoId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_RefPoId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "RefPoId",
                table: "ProductionIssueCompSub");
        }
    }
}
