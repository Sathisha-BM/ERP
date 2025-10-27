using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStoresToMaterialReq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReq_Stores_StoreId",
                table: "MaterialReq");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReq_StoreId",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "MaterialReq");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StoreId",
                table: "MaterialReq",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_StoreId",
                table: "MaterialReq",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReq_Stores_StoreId",
                table: "MaterialReq",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
