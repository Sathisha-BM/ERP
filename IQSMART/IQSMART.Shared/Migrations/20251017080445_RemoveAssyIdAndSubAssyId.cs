using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAssyIdAndSubAssyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReq_Item_AssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReq_Item_SubAssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReq_AssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReq_SubAssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "AssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "AssyId",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "SubAssemblyItemId",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "SubAssyId",
                table: "MaterialReq");

            migrationBuilder.AlterColumn<int>(
                name: "AssyId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "AssyId",
                table: "MaterialReqSub",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssemblyItemId",
                table: "MaterialReq",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssyId",
                table: "MaterialReq",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubAssemblyItemId",
                table: "MaterialReq",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubAssyId",
                table: "MaterialReq",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_AssemblyItemId",
                table: "MaterialReq",
                column: "AssemblyItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_SubAssemblyItemId",
                table: "MaterialReq",
                column: "SubAssemblyItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReq_Item_AssemblyItemId",
                table: "MaterialReq",
                column: "AssemblyItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReq_Item_SubAssemblyItemId",
                table: "MaterialReq",
                column: "SubAssemblyItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
