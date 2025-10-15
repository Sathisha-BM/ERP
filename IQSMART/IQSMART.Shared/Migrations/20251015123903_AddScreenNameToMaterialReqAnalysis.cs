using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddScreenNameToMaterialReqAnalysis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster");

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 50, 50, "Material-Req Analysis" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 50, true, true, true, true, null, null, false, null, 50, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_CompMaster_RMId",
                table: "CompMaster",
                column: "RMId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompMaster_Item_RMId",
                table: "CompMaster",
                column: "RMId",
                principalTable: "Item",
                principalColumn: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_CompMaster_Item_RMId",
                table: "CompMaster");

            migrationBuilder.DropIndex(
                name: "IX_CompMaster_RMId",
                table: "CompMaster");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
