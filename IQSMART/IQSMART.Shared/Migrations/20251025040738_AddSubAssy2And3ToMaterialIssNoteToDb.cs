using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSubAssy2And3ToMaterialIssNoteToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubAssyId2",
                table: "MaterialIssNote",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubAssyId3",
                table: "MaterialIssNote",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_SubAssyId2",
                table: "MaterialIssNote",
                column: "SubAssyId2");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_SubAssyId3",
                table: "MaterialIssNote",
                column: "SubAssyId3");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId2",
                table: "MaterialIssNote",
                column: "SubAssyId2",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId3",
                table: "MaterialIssNote",
                column: "SubAssyId3",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId2",
                table: "MaterialIssNote");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId3",
                table: "MaterialIssNote");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssNote_SubAssyId2",
                table: "MaterialIssNote");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssNote_SubAssyId3",
                table: "MaterialIssNote");

            migrationBuilder.DropColumn(
                name: "SubAssyId2",
                table: "MaterialIssNote");

            migrationBuilder.DropColumn(
                name: "SubAssyId3",
                table: "MaterialIssNote");
        }
    }
}
