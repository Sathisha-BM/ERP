using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSomMoreFieldToTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "IssuedQty",
                table: "ProductionIssueAssyTrack",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "ProductionIssueAssyTrack",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RefIssueSubId",
                table: "ProductionIssueAssyTrack",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_ItemId",
                table: "ProductionIssueAssyTrack",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefIssueSubId",
                table: "ProductionIssueAssyTrack",
                column: "RefIssueSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueAssyTrack_Item_ItemId",
                table: "ProductionIssueAssyTrack",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueAssyTrack_ProductionIssueAssySub_RefIssueSubId",
                table: "ProductionIssueAssyTrack",
                column: "RefIssueSubId",
                principalTable: "ProductionIssueAssySub",
                principalColumn: "IssueSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueAssyTrack_Item_ItemId",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueAssyTrack_ProductionIssueAssySub_RefIssueSubId",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueAssyTrack_ItemId",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueAssyTrack_RefIssueSubId",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropColumn(
                name: "IssuedQty",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ProductionIssueAssyTrack");

            migrationBuilder.DropColumn(
                name: "RefIssueSubId",
                table: "ProductionIssueAssyTrack");
        }
    }
}
