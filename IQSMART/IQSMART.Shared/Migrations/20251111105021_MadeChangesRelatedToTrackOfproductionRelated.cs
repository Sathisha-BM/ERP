using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MadeChangesRelatedToTrackOfproductionRelated : Migration
    {
        /// <inheritdoc />
        /// 
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "ProductionReturnAssyTrack",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_ItemId",
                table: "ProductionReturnAssyTrack",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ItemId",
                table: "ProductionReturnAssyTrack",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssyTrack_Item_ItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnAssyTrack_ItemId",
                table: "ProductionReturnAssyTrack");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ProductionReturnAssyTrack");
        }
    }
}
