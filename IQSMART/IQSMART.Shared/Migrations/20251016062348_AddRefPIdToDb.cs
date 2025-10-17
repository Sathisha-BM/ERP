using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRefPIdToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefPoDate",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "RefPoNo",
                table: "MaterialReqSub");

            migrationBuilder.AddColumn<int>(
                name: "RefPoId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefPoId",
                table: "MaterialReqSub",
                column: "RefPoId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPo_RefPoId",
                table: "MaterialReqSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPo_RefPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "RefPoId",
                table: "MaterialReqSub");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefPoDate",
                table: "MaterialReqSub",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RefPoNo",
                table: "MaterialReqSub",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
