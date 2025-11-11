using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPartIteminProductionAssemblyReturnTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "ProductionReturnAssyTrack",
                newName: "ReturnItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionReturnAssyTrack_ItemId",
                table: "ProductionReturnAssyTrack",
                newName: "IX_ProductionReturnAssyTrack_ReturnItemId");

            migrationBuilder.AddColumn<int>(
                name: "IssueItemId",
                table: "ProductionReturnAssyTrack",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IssueQty",
                table: "ProductionReturnAssyTrack",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_IssueItemId",
                table: "ProductionReturnAssyTrack",
                column: "IssueItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_IssueItemId",
                table: "ProductionReturnAssyTrack",
                column: "IssueItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ReturnItemId",
                table: "ProductionReturnAssyTrack",
                column: "ReturnItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_IssueItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ReturnItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnAssyTrack_IssueItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropColumn(
                name: "IssueItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropColumn(
                name: "IssueQty",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.RenameColumn(
                name: "ReturnItemId",
                table: "ProductionReturnAssyTrack",
                newName: "ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionReturnAssyTrack_ReturnItemId",
                table: "ProductionReturnAssyTrack",
                newName: "IX_ProductionReturnAssyTrack_ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ItemId",
                table: "ProductionReturnAssyTrack",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
