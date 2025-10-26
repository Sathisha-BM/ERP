using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveParentIdinAssemblyDef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssmblyDef_AssmblyDef_ParentBomId",
                table: "AssmblyDef");

            migrationBuilder.DropIndex(
                name: "IX_AssmblyDef_ParentBomId",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "ParentBomId",
                table: "AssmblyDef");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentBomId",
                table: "AssmblyDef",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssmblyDef_ParentBomId",
                table: "AssmblyDef",
                column: "ParentBomId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssmblyDef_AssmblyDef_ParentBomId",
                table: "AssmblyDef",
                column: "ParentBomId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
