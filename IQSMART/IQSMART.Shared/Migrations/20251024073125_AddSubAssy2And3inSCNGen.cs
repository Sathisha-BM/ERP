using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSubAssy2And3inSCNGen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubAssyId2",
                table: "SCNGen",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubAssyId3",
                table: "SCNGen",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SCNGen_SubAssyId2",
                table: "SCNGen",
                column: "SubAssyId2");

            migrationBuilder.CreateIndex(
                name: "IX_SCNGen_SubAssyId3",
                table: "SCNGen",
                column: "SubAssyId3");

            migrationBuilder.AddForeignKey(
                name: "FK_SCNGen_Item_SubAssyId2",
                table: "SCNGen",
                column: "SubAssyId2",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SCNGen_Item_SubAssyId3",
                table: "SCNGen",
                column: "SubAssyId3",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SCNGen_Item_SubAssyId2",
                table: "SCNGen");

            migrationBuilder.DropForeignKey(
                name: "FK_SCNGen_Item_SubAssyId3",
                table: "SCNGen");

            migrationBuilder.DropIndex(
                name: "IX_SCNGen_SubAssyId2",
                table: "SCNGen");

            migrationBuilder.DropIndex(
                name: "IX_SCNGen_SubAssyId3",
                table: "SCNGen");

            migrationBuilder.DropColumn(
                name: "SubAssyId2",
                table: "SCNGen");

            migrationBuilder.DropColumn(
                name: "SubAssyId3",
                table: "SCNGen");
        }
    }
}
