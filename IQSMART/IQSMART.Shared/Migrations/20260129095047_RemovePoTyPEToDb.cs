using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemovePoTyPEToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchPo_PoType_PoTypeId",
                table: "PurchPo");

            migrationBuilder.DropIndex(
                name: "IX_PurchPo_PoTypeId",
                table: "PurchPo");

            migrationBuilder.DropColumn(
                name: "PoTypeId",
                table: "PurchPo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PoTypeId",
                table: "PurchPo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_PoTypeId",
                table: "PurchPo",
                column: "PoTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchPo_PoType_PoTypeId",
                table: "PurchPo",
                column: "PoTypeId",
                principalTable: "PoType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
