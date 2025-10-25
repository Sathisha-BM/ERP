using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ForAssemblyModifyAddedReferenceItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModify_AssyId",
                table: "AssemblyModify",
                column: "AssyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_Item_AssyId",
                table: "AssemblyModify",
                column: "AssyId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_Item_AssyId",
                table: "AssemblyModify");

            migrationBuilder.DropIndex(
                name: "IX_AssemblyModify_AssyId",
                table: "AssemblyModify");
        }
    }
}
