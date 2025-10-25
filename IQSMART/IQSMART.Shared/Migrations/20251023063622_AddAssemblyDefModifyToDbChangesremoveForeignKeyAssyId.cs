using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddAssemblyDefModifyToDbChangesremoveForeignKeyAssyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify");

            migrationBuilder.DropIndex(
                name: "IX_AssemblyModify_AssyId",
                table: "AssemblyModify");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModify_AssyId",
                table: "AssemblyModify",
                column: "AssyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify",
                column: "AssyId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
