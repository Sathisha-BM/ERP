using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRefBomIdinScngenSubinDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFromBOM",
                table: "SCNGenSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RefBomId",
                table: "SCNGenSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SCNGenSub_RefBomId",
                table: "SCNGenSub",
                column: "RefBomId");

            migrationBuilder.AddForeignKey(
                name: "FK_SCNGenSub_AssmblyDef_RefBomId",
                table: "SCNGenSub",
                column: "RefBomId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SCNGenSub_AssmblyDef_RefBomId",
                table: "SCNGenSub");

            migrationBuilder.DropIndex(
                name: "IX_SCNGenSub_RefBomId",
                table: "SCNGenSub");

            migrationBuilder.DropColumn(
                name: "IsFromBOM",
                table: "SCNGenSub");

            migrationBuilder.DropColumn(
                name: "RefBomId",
                table: "SCNGenSub");
        }
    }
}
