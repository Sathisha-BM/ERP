using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddParentIdinAssemblyDef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefBomId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentBomId",
                table: "AssmblyDef",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefBomId",
                table: "MaterialReqSub",
                column: "RefBomId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_RefBomId",
                table: "MaterialReqSub",
                column: "RefBomId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssmblyDef_AssmblyDef_ParentBomId",
                table: "AssmblyDef");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_RefBomId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefBomId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_AssmblyDef_ParentBomId",
                table: "AssmblyDef");

            migrationBuilder.DropColumn(
                name: "RefBomId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "ParentBomId",
                table: "AssmblyDef");
        }
    }
}
