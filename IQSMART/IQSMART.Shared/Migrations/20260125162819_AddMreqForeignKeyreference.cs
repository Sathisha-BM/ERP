using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMreqForeignKeyreference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MaterialReq_MaterialReqMreqId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_MaterialReqMreqId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "MaterialReqMreqId",
                table: "MaterialReqSub");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_MreqId",
                table: "MaterialReqSub",
                column: "MreqId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MaterialReq_MreqId",
                table: "MaterialReqSub",
                column: "MreqId",
                principalTable: "MaterialReq",
                principalColumn: "MreqId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MaterialReq_MreqId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_MreqId",
                table: "MaterialReqSub");

            migrationBuilder.AddColumn<int>(
                name: "MaterialReqMreqId",
                table: "MaterialReqSub",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_MaterialReqMreqId",
                table: "MaterialReqSub",
                column: "MaterialReqMreqId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MaterialReq_MaterialReqMreqId",
                table: "MaterialReqSub",
                column: "MaterialReqMreqId",
                principalTable: "MaterialReq",
                principalColumn: "MreqId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
